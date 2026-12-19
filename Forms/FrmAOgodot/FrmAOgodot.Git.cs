using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Threading;
using AOUpdate.Core;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot : Form
    {


        private sealed class DatosRepoGitHub
        {
            public string NombreRepo { get; set; }
            public bool EsPrivado { get; set; }
            public string Token { get; set; }
        }

        private bool TryPedirDatosRepoGitHub(out DatosRepoGitHub datos)
        {
            datos = null;
            var configGit = ConfigGit.Cargar();
            using var form = new FrmCrearRepoGitHub(configGit, config.ModoOscuro);
            if (ReviewNavigation.Mostrar(this, form) != DialogResult.OK)
                return false;

            // El diálogo solo guarda preferencias tras validar el nombre y el PAT.
            datos = new DatosRepoGitHub
            {
                NombreRepo = form.NombreRepositorio,
                EsPrivado = form.EsPrivado,
                Token = form.TokenGitHub
            };
            return true;
        }

        // Evita cmd.exe: ningún argumento del usuario se interpreta como comando de shell.
        private static (int ExitCode, string Output, string Error) EjecutarGit(string workingDirectory, params string[] args)
        {
            var psi = new ProcessStartInfo("git")
            {
                WorkingDirectory = workingDirectory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            foreach (var arg in args) psi.ArgumentList.Add(arg);
            using var process = new Process { StartInfo = psi };
            process.Start();
            // Lecturas concurrentes para evitar bloqueos si se llenan stdout y stderr.
            var outputTask = process.StandardOutput.ReadToEndAsync();
            var errorTask = process.StandardError.ReadToEndAsync();
            process.WaitForExit();
            Task.WaitAll(outputTask, errorTask);
            return (process.ExitCode, outputTask.Result, errorTask.Result);
        }

        private static async Task<bool> ExisteGitEnPathAsync()
        {
            try
            {
                var resultado = await GitProcessRunner.RunAsync(Environment.CurrentDirectory,
                    CancellationToken.None, "--version");
                return resultado.ExitCode == 0;
            }
            catch
            {
                return false;
            }
        }

        private static bool TryElegirCarpeta(string descripcion, string rutaInicial, out string rutaElegida)
        {
            rutaElegida = null;
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = descripcion;
                fbd.ShowNewFolderButton = false;
                if (!string.IsNullOrWhiteSpace(rutaInicial) && Directory.Exists(rutaInicial))
                    fbd.SelectedPath = rutaInicial;

                if (fbd.ShowDialog() != DialogResult.OK)
                    return false;

                if (string.IsNullOrWhiteSpace(fbd.SelectedPath) || !Directory.Exists(fbd.SelectedPath))
                    return false;

                rutaElegida = fbd.SelectedPath;
                return true;
            }
        }

        // La creación remota y los pasos Git no son transaccionales: cancelar no revierte
        // un repositorio ya creado ni deshace los cambios locales.
        private async Task<bool> CrearRepoGitHubYPublicarAsync(
            string carpeta, DatosRepoGitHub datos, CancellationToken token)
        {
            bool repoRemotoCreado = false;
            bool commitLocalCreado = false;
            string urlRepo = null;
            try
            {
                token.ThrowIfCancellationRequested();
                if (!Directory.Exists(carpeta))
                {
                    AddLine("error", "La carpeta seleccionada ya no existe.");
                    return false;
                }

                // Evitar crear repositorios remotos con un nombre inválido o en un directorio
                // cuyo origen Git podría apuntar a otro proyecto.
                if (!System.Text.RegularExpressions.Regex.IsMatch(
                    datos.NombreRepo, @"^[a-zA-Z0-9._-]+$"))
                {
                    AddLine("error", "Nombre de repositorio no válido. Usa letras, números, ., _ o -.");
                    return false;
                }
                var checkRepo = await GitProcessRunner.RunAsync(carpeta, token,
                    "rev-parse", "--is-inside-work-tree");
                bool gitExistente = checkRepo.ExitCode == 0 &&
                    checkRepo.Output.Trim().Equals("true", StringComparison.OrdinalIgnoreCase);
                if (gitExistente)
                {
                    var remote = await GitProcessRunner.RunAsync(carpeta, token, "remote", "get-url", "origin");
                    if (remote.ExitCode == 0)
                    {
                        AddLine("error", "La carpeta ya tiene un remote 'origin'. No se cambiará ni sobrescribirá automáticamente.");
                        return false;
                    }
                }

                AddLine("info", "Creando repositorio en GitHub...");
                AddSeparator();
                using var http = new HttpClient { BaseAddress = new Uri("https://api.github.com/") };
                http.DefaultRequestHeaders.UserAgent.ParseAdd("AOUpdate");
                http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
                http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", datos.Token);

                var payload = JsonSerializer.Serialize(new { name = datos.NombreRepo, @private = datos.EsPrivado });
                using var content = new StringContent(payload, Encoding.UTF8, "application/json");
                using var respuesta = await http.PostAsync("user/repos", content, token);
                var cuerpo = await respuesta.Content.ReadAsStringAsync(token);
                if (!respuesta.IsSuccessStatusCode)
                {
                    AddLine("error", "No se pudo crear el repositorio: HTTP " + (int)respuesta.StatusCode);
                    if (!string.IsNullOrWhiteSpace(cuerpo))
                        AddLine("error", cuerpo.Length > 1000 ? cuerpo.Substring(0, 1000) : cuerpo);
                    return false;
                }
                repoRemotoCreado = true;

                // Obtener la URL que GitHub devuelve, sin presuponer el usuario propietario.
                using (var documento = JsonDocument.Parse(cuerpo))
                {
                    var raiz = documento.RootElement;
                    urlRepo = raiz.GetProperty("clone_url").GetString();
                    if (!Uri.TryCreate(urlRepo, UriKind.Absolute, out var direccion) ||
                        direccion.Scheme != Uri.UriSchemeHttps ||
                        !direccion.Host.Equals("github.com", StringComparison.OrdinalIgnoreCase))
                        throw new InvalidOperationException("GitHub devolvió una URL de repositorio no válida.");
                }
                AddLine("success", "Repositorio remoto creado: " + urlRepo);
                token.ThrowIfCancellationRequested();

                if (!gitExistente)
                {
                    var init = await GitProcessRunner.RunAsync(carpeta, token, "init");
                    if (init.ExitCode != 0) { AddLine("error", "git init: " + init.Error); return false; }
                }
                var add = await GitProcessRunner.RunAsync(carpeta, token, "add", ".");
                if (add.ExitCode != 0) { AddLine("error", "git add: " + add.Error); return false; }

                // Un repositorio existente puede tener ya commits o estar sin cambios.
                var staged = await GitProcessRunner.RunAsync(carpeta, token, "diff", "--cached", "--quiet");
                if (staged.ExitCode == 1)
                {
                    var commit = await GitProcessRunner.RunAsync(carpeta, token, "commit", "-m", "Inicial");
                    if (commit.ExitCode != 0) { AddLine("error", "git commit: " + commit.Error + commit.Output); return false; }
                    commitLocalCreado = true;
                }
                else if (staged.ExitCode != 0)
                {
                    AddLine("error", "No se pudo comprobar el contenido preparado para commit: " + staged.Error);
                    return false;
                }

                var head = await GitProcessRunner.RunAsync(carpeta, token, "rev-parse", "--verify", "HEAD");
                if (head.ExitCode != 0)
                {
                    AddLine("error", "No hay commits para publicar. Agrega archivos antes de crear el repositorio.");
                    return false;
                }
                var rama = await GitProcessRunner.RunAsync(carpeta, token, "branch", "-M", "main");
                if (rama.ExitCode != 0) { AddLine("error", "git branch: " + rama.Error); return false; }
                var remoteAdd = await GitProcessRunner.RunAsync(carpeta, token,
                    "remote", "add", "origin", urlRepo);
                if (remoteAdd.ExitCode != 0)
                {
                    AddLine("error", "No se pudo configurar origin: " + remoteAdd.Error);
                    return false;
                }
                AddLine("info", "Publicando en GitHub...");
                var push = await GitProcessRunner.RunAsync(carpeta, token,
                    "push", "-u", "origin", "main");
                if (push.ExitCode != 0)
                {
                    MostrarErrorPush(push.ExitCode, push.Output, push.Error);
                    AddLine("warning", "El repositorio GitHub ya existe. Comprueba el remote y publica manualmente cuando resuelvas el error.");
                    return false;
                }
                AddLine("success", "Repositorio publicado correctamente en GitHub.");
                return true;
            }
            catch (OperationCanceledException)
            {
                if (repoRemotoCreado)
                {
                    // La API confirmó la creación, pero un push cancelado puede haber
                    // llegado al remoto: no afirmar que está vacío ni intentar borrarlo.
                    AddLine("warning", "Operación cancelada. GitHub confirmó la creación del repositorio.");
                    if (!string.IsNullOrWhiteSpace(urlRepo))
                        AddLine("info", "Repositorio remoto: " + urlRepo);
                    AddLine("warning", "Publicación interrumpida: no se ha confirmado que el push terminara.");
                    if (commitLocalCreado)
                        AddLine("info", "El commit local permanece guardado.");
                    AddLine("info", "No se ha borrado el repositorio. Comprueba GitHub antes de reintentar.");
                }
                else
                {
                    // HTTP puede haberse procesado aunque el cliente ya no recibiera respuesta.
                    AddLine("warning", "Operación cancelada antes de confirmar la creación en GitHub.");
                    AddLine("info", "No se sabe si GitHub llegó a crear el repositorio.");
                    AddLine("info", "Comprueba tu cuenta de GitHub antes de reintentar.");
                    AddLine("info", "No se ha eliminado ningún repositorio automáticamente.");
                }
                return false;
            }
            catch (Exception ex)
            {
                AddLine("error", "Error al crear repositorio: " + ex.Message);
                if (repoRemotoCreado)
                    AddLine("warning", "El repositorio remoto ya se creó: " + urlRepo + ". Comprueba GitHub antes de reintentar.");
                return false;
            }
        }

        private async void crearRepoEnGitHubToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (operacionGitCts != null || preparandoOperacionGit) return;
            lvCambios.Items.Clear();
            bool gitDisponible;
            preparandoOperacionGit = true;
            try { gitDisponible = await ExisteGitEnPathAsync(); }
            finally { preparandoOperacionGit = false; }
            // Mientras Git respondía pudo cerrarse la ventana o empezar otra operación.
            if (IsDisposed || operacionGitCts != null) return;
            if (!gitDisponible)
            {
                AddLine("error", "Git no está instalado o no está en PATH.");
                return;
            }
            if (!TryElegirCarpeta("Selecciona la carpeta que quieres subir a GitHub", repoPath, out var carpeta))
            {
                AddLine("info", "Operación cancelada antes de empezar.");
                return;
            }
            if (!TryPedirDatosRepoGitHub(out var datos))
            {
                AddLine("info", "Operación cancelada antes de empezar.");
                return;
            }
            if (FrmDialogoTematico.Mostrar(this,
                "Se creará un repositorio remoto en GitHub y se publicará el contenido de:\n\n" + carpeta +
                "\n\nCancelar después de la creación no eliminará el repositorio remoto. ¿Continuar?",
                "Confirmar creación y publicación", MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            var token = IniciarOperacionGit();
            try
            {
                if (await CrearRepoGitHubYPublicarAsync(carpeta, datos, token))
                {
                    // La operación sigue activa; registrar la nueva ruta al terminar.
                    repoCreadoPendiente = carpeta;
                }
            }
            finally
            {
                TerminarOperacionGit();
                if (repoCreadoPendiente != null)
                {
                    string nuevo = repoCreadoPendiente;
                    repoCreadoPendiente = null;
                    RegistrarRepositorio(nuevo);
                }
            }
        }

        private async void CambiarRama()
        {
            if (operacionGitCts != null) return;
            string carpeta = repoPath;
            if (string.IsNullOrWhiteSpace(carpeta) || !Directory.Exists(carpeta))
            {
                AddLine("error", "Selecciona primero un repositorio válido.");
                return;
            }

            // La configuración guarda un valor por defecto, no una lista de ramas reales.
            // Mostrar las ramas locales, la configurada y las opciones históricas.
            string[] ramasLocales = Array.Empty<string>();
            string ramaActual = string.Empty;
            try
            {
                var ramas = await GitProcessRunner.RunAsync(carpeta, CancellationToken.None,
                    "branch", "--list", "--format=%(refname:short)");
                if (ramas.ExitCode != 0)
                {
                    AddLine("error", "No se pueden consultar las ramas: " + ramas.Error.Trim());
                    return;
                }
                ramasLocales = ramas.Output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                var actual = await GitProcessRunner.RunAsync(carpeta, CancellationToken.None,
                    "branch", "--show-current");
                if (actual.ExitCode == 0) ramaActual = actual.Output.Trim();
            }
            catch (Exception ex)
            {
                AddLine("error", "No se pueden consultar las ramas: " + ex.Message);
                return;
            }

            using var dialogo = new FrmSelectorRama(ramasLocales, config.RamaPorDefecto,
                ramaActual, config.ModoOscuro);
            if (ReviewNavigation.Mostrar(this, dialogo) != DialogResult.OK) return;
            string rama = dialogo.RamaSeleccionada;
            if (string.Equals(rama, ramaActual, StringComparison.Ordinal))
            {
                AddLine("info", "Ya estás en la rama '" + rama + "'.");
                return;
            }

            var token = IniciarOperacionGit();
            try
            {
                // Validar el nombre con Git; no aceptar opciones ni expresiones como 'HEAD~1'.
                var validar = await GitProcessRunner.RunAsync(carpeta, token,
                    "check-ref-format", "--branch", rama);
                if (validar.ExitCode != 0)
                {
                    AddLine("warning", "Nombre de rama no válido: " + rama);
                    return;
                }
                var existe = await GitProcessRunner.RunAsync(carpeta, token,
                    "show-ref", "--verify", "--quiet", "refs/heads/" + rama);
                if (existe.ExitCode != 0 && existe.ExitCode != 1)
                {
                    AddLine("error", "No se ha podido comprobar si existe la rama: " + existe.Error.Trim());
                    return;
                }

                bool crear = existe.ExitCode == 1;
                if (crear)
                {
                    if (FrmDialogoTematico.Mostrar(this,
                        "La rama '" + rama + "' no existe localmente.\n\n" +
                        "¿Quieres crearla desde la rama actual y cambiar a ella?",
                        "Crear nueva rama", MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                        return;
                }

                AddLine("info", (crear ? "Creando y cambiando a la rama: " : "Cambiando a la rama: ") + rama);
                var checkout = crear
                    ? await GitProcessRunner.RunAsync(carpeta, token, "checkout", "-b", rama)
                    : await GitProcessRunner.RunAsync(carpeta, token, "checkout", rama);
                if (checkout.ExitCode != 0)
                {
                    AddLine("error", "No se pudo " + (crear ? "crear/cambiar" : "cambiar") +
                        " la rama: " + checkout.Error.Trim());
                    return;
                }
                AddLine("success", (crear ? "Rama creada y seleccionada: " : "Cambiado a la rama: ") + rama);
                var salida = (checkout.Output + Environment.NewLine + checkout.Error).Trim();
                if (!string.IsNullOrWhiteSpace(salida)) AddLine("info", salida);
            }
            catch (OperationCanceledException)
            {
                AddLine("warning", "Cambio de rama interrumpido. Comprueba la rama actual y el estado del repositorio.");
            }
            catch (Exception ex)
            {
                AddLine("error", "Error al cambiar de rama: " + ex.Message);
            }
            finally { TerminarOperacionGit(); }
        }

        private async void VerCommits()
        {
            if (operacionGitCts != null) return;
            lvCambios.Items.Clear();
            AddLine("info", "Consultando commits nuevos...");
            var token = IniciarOperacionGit();
            var carpeta = repoPath;
            try
            {
                if (string.IsNullOrWhiteSpace(carpeta) || !Directory.Exists(carpeta))
                    throw new DirectoryNotFoundException("Selecciona primero un repositorio válido.");

                var fetch = await GitProcessRunner.RunAsync(carpeta, token, "fetch", "--prune");
                RegistrarComprobacionRemota(fetch.ExitCode == 0);
                if (fetch.ExitCode != 0)
                {
                    AddLine("error", "No se pudo actualizar la información remota: " + fetch.Error + fetch.Output);
                    return;
                }

                var rama = await GitProcessRunner.RunAsync(carpeta, token, "branch", "--show-current");
                if (rama.ExitCode != 0)
                {
                    AddLine("error", "No se pudo determinar la rama: " + rama.Error);
                    return;
                }
                var ramaActual = rama.Output.Trim();
                if (string.IsNullOrWhiteSpace(ramaActual))
                {
                    AddLine("warning", "No hay una rama actual (HEAD desacoplado o repositorio sin commits).");
                    return;
                }

                // Usar argumentos separados; nunca concatenar comandos para ejecutar en shell.
                var remoto = "origin/" + ramaActual;
                var resultado = await GitProcessRunner.RunAsync(carpeta, token,
                    "log", "--oneline", "HEAD.." + remoto);
                if (resultado.ExitCode != 0)
                {
                    AddLine("error", "No se pudo consultar " + remoto + ": " + resultado.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(resultado.Output))
                {
                    AddLine("success", "No hay commits nuevos en " + remoto + ".");
                    return;
                }

                AddLine("info", "Commits nuevos en " + remoto + ":");
                AddSeparator();
                foreach (var linea in resultado.Output.Split('\n'))
                    if (!string.IsNullOrWhiteSpace(linea)) AddLine("file", linea.Trim());
            }
            catch (OperationCanceledException)
            {
                AddLine("warning", "Consulta de commits nuevos cancelada.");
            }
            catch (Exception ex)
            {
                AddLine("error", "Error al consultar commits nuevos: " + ex.Message);
            }
            finally { TerminarOperacionGit(); }
        }

        private async void btnDescartar_Click(object sender, EventArgs e)
        {
            if (operacionGitCts != null) return;
            var carpeta = repoPath;
            if (string.IsNullOrWhiteSpace(carpeta) || !Directory.Exists(carpeta))
            {
                AddLine("error", "Selecciona primero un repositorio válido.");
                return;
            }

            // La vista previa no modifica el repositorio: se consulta antes de confirmar.
            // Se inicia una operación cancelable antes de consultar para no bloquear la UI.
            lvCambios.Items.Clear();
            AddLine("info", "Preparando vista previa de los cambios que se descartarían...");
            var token = IniciarOperacionGit();
            bool descartando = false;
            bool restoreTerminado = false;
            try
            {
                var estado = await GitProcessRunner.RunAsync(carpeta, token, "status", "--short");
                if (estado.ExitCode != 0)
                {
                    AddLine("error", "No se pudo consultar el estado: " + estado.Error);
                    return;
                }
                var vistaClean = await GitProcessRunner.RunAsync(carpeta, token, "clean", "-nd");
                if (vistaClean.ExitCode != 0)
                {
                    AddLine("error", "No se pudo consultar los archivos no versionados: " + vistaClean.Error);
                    return;
                }
                if (string.IsNullOrWhiteSpace(estado.Output) && string.IsNullOrWhiteSpace(vistaClean.Output))
                {
                    AddLine("success", "No hay cambios que descartar.");
                    return;
                }

                // Limitar el texto del MessageBox; si hay demasiados archivos,
                // pedir revisar el resultado completo con git status antes de descartar.
                var vista = estado.Output.Trim();
                var eliminables = vistaClean.Output.Trim();
                if (vista.Length + eliminables.Length > 3000)
                {
                    AddLine("warning", "Demasiados archivos para una vista previa segura. Revisa el resultado de git status --short y git clean -nd en una terminal.");
                    return;
                }
                if (string.IsNullOrWhiteSpace(vista)) vista = "(Sin cambios en archivos versionados)";
                if (string.IsNullOrWhiteSpace(eliminables)) eliminables = "(Sin archivos no versionados que se borrarían)";

                // Los mensajes de vista previa identifican los archivos afectados.
                // No ejecutar ninguna instrucción destructiva antes de confirmar.
                var confirmacion = FrmDialogoTematico.Mostrar(this,
                    "Vas a DESCARTAR cambios locales.\n\n" +
                    "Estado actual:\n" + vista + "\n\n" +
                    "git clean -fd eliminará:\n" + eliminables + "\n\n" +
                    "Esta operación NO se puede deshacer. ¿Continuar?",
                    "Confirmar descarte de cambios", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

                token.ThrowIfCancellationRequested();
                if (confirmacion != DialogResult.Yes)
                {
                    AddLine("info", "Descarte cancelado por el usuario. No se ha modificado nada.");
                    return;
                }

                descartando = true;
                AddLine("warning", "Descartando cambios locales...");
                AddSeparator();
                var restore = await GitProcessRunner.RunAsync(carpeta, token, "restore", ".");
                if (restore.ExitCode != 0)
                {
                    AddLine("error", "Falló git restore: " + restore.Error + restore.Output);
                    return;
                }
                restoreTerminado = true;
                var clean = await GitProcessRunner.RunAsync(carpeta, token, "clean", "-fd");
                if (clean.ExitCode != 0)
                {
                    AddLine("error", "Se restauraron archivos versionados, pero falló git clean: " + clean.Error + clean.Output);
                    return;
                }
                AddLine("success", "Cambios locales descartados correctamente.");
                AddLine("info", "Pulsa Comprobar para verificar el estado del repositorio.");
            }
            catch (OperationCanceledException)
            {
                AddLine("warning", descartando
                    ? (restoreTerminado
                        ? "Descarte interrumpido tras git restore: podrían haberse borrado archivos. Comprueba git status."
                        : "Descarte interrumpido: podrían existir cambios parciales. Comprueba git status.")
                    : "Vista previa cancelada. No se inició el descarte.");
            }
            catch (Exception ex)
            {
                AddLine("error", "Error al descartar cambios: " + ex.Message);
            }
            finally { TerminarOperacionGit(); }
        }

        private async void btnComprobar_Click(object sender, EventArgs e)
        {
            if (operacionGitCts != null) return;
            lvCambios.Items.Clear();
            AddLine("info", "Comprobando cambios del repositorio...");
            var token = IniciarOperacionGit();
            var carpeta = repoPath;
            try
            {
                if (string.IsNullOrWhiteSpace(carpeta) || !Directory.Exists(carpeta))
                    throw new DirectoryNotFoundException("Selecciona primero una carpeta de repositorio válida.");

                var fetch = await GitProcessRunner.RunAsync(carpeta, token, "fetch", "--prune");
                RegistrarComprobacionRemota(fetch.ExitCode == 0);
                if (fetch.ExitCode != 0) { AddLine("error", fetch.Error + fetch.Output); return; }

                var rama = await GitProcessRunner.RunAsync(carpeta, token, "rev-parse", "--abbrev-ref", "HEAD");
                if (rama.ExitCode != 0) { AddLine("error", rama.Error); return; }
                string branch = rama.Output.Trim();
                AddLine("info", "Rama actual: " + branch);
                AddSeparator();

                var divergencia = await GitProcessRunner.RunAsync(carpeta, token,
                    "rev-list", "--left-right", "--count", "origin/" + branch + "..." + branch);
                if (divergencia.ExitCode == 0 &&
                    GitOutputParser.TryParseDivergence(divergencia.Output.Trim(), out int behind, out int ahead))
                {
                    if (behind == 0 && ahead == 0)
                        AddLine("success", "Estás sincronizado con origin/" + branch);
                    else
                    {
                        if (behind > 0) AddLine("warning", "Necesitas actualizar: " + behind + " commits detrás");
                        if (ahead > 0) AddLine("warning", "Tienes commits locales: " + ahead + " por delante");
                    }
                }
                else AddLine("warning", "No se pudo determinar la divergencia con el remoto.");

                AddSeparator();
                var estado = await GitProcessRunner.RunAsync(carpeta, token, "status", "--porcelain");
                if (estado.ExitCode != 0) { AddLine("error", estado.Error); return; }
                if (string.IsNullOrWhiteSpace(estado.Output))
                    AddLine("success", "No hay cambios locales. Todo limpio.");
                else
                {
                    AddLine("warning", "Cambios locales detectados:");
                    AddSeparator();
                    foreach (var linea in estado.Output.Split('\n'))
                        if (!string.IsNullOrWhiteSpace(linea)) AddLine("file", linea.Trim());
                }
            }
            catch (OperationCanceledException)
            {
                AddLine("warning", "Comprobación cancelada por el usuario.");
            }
            catch (Exception ex)
            {
                AddLine("error", "Error al comprobar: " + ex.Message);
            }
            finally { TerminarOperacionGit(); }
        }

        private async void btnActualizar_Click(object sender, EventArgs e)
        {
            if (operacionGitCts != null) return;
            lvCambios.Items.Clear();
            AddLine("info", "Actualizando repositorio...");
            var token = IniciarOperacionGit();
            var carpeta = repoPath;
            try
            {
                if (string.IsNullOrWhiteSpace(carpeta) || !Directory.Exists(carpeta))
                    throw new DirectoryNotFoundException("Selecciona primero una carpeta de repositorio válida.");

                var fetch = await GitProcessRunner.RunAsync(carpeta, token, "fetch", "--prune");
                RegistrarComprobacionRemota(fetch.ExitCode == 0);
                if (fetch.ExitCode != 0) { AddLine("error", "Fetch: " + fetch.Error + fetch.Output); return; }

                var rama = await GitProcessRunner.RunAsync(carpeta, token, "rev-parse", "--abbrev-ref", "HEAD");
                if (rama.ExitCode != 0) { AddLine("error", rama.Error); return; }
                string branch = rama.Output.Trim();

                var anterior = await GitProcessRunner.RunAsync(carpeta, token, "rev-parse", "HEAD");
                if (anterior.ExitCode != 0) { AddLine("error", anterior.Error); return; }
                var shaAnterior = anterior.Output.Trim();
                AddLine("info", "Antes: " + branch + " @ " + shaAnterior);

                // Cancelar durante pull detiene Git, pero podría haber cambios parciales
                // en el repositorio. No hacemos restore/reset automáticamente.
                var pull = await GitProcessRunner.RunAsync(carpeta, token, "pull");
                RegistrarComprobacionRemota(pull.ExitCode == 0);
                if (pull.ExitCode != 0) { AddLine("error", "Pull: " + pull.Error + pull.Output); return; }
                if (!string.IsNullOrWhiteSpace(pull.Output)) AddLine("info", pull.Output.Trim());
                if (!string.IsNullOrWhiteSpace(pull.Error)) AddLine("warning", pull.Error.Trim());

                var posterior = await GitProcessRunner.RunAsync(carpeta, token, "rev-parse", "HEAD");
                if (posterior.ExitCode != 0) { AddLine("error", posterior.Error); return; }
                var shaPosterior = posterior.Output.Trim();
                AddLine("info", "Después: " + branch + " @ " + shaPosterior);
                AddSeparator();

                if (string.Equals(shaAnterior, shaPosterior, StringComparison.OrdinalIgnoreCase))
                    AddLine("success", "Ya estabas actualizado. No hubo commits nuevos.");
                else
                {
                    AddLine("success", "Repositorio actualizado.");
                    var commits = await GitProcessRunner.RunAsync(carpeta, token, "log", "--oneline", shaAnterior + ".." + shaPosterior);
                    if (commits.ExitCode == 0)
                        foreach (var linea in commits.Output.Split('\n'))
                            if (!string.IsNullOrWhiteSpace(linea)) AddLine("file", linea.Trim());
                }

                var estado = await GitProcessRunner.RunAsync(carpeta, token, "status", "-sb");
                if (estado.ExitCode == 0) AddLine("info", estado.Output.Trim());
            }
            catch (OperationCanceledException)
            {
                AddLine("warning", "Actualización cancelada. Comprueba el estado del repositorio antes de continuar: si se interrumpió pull, podrían existir cambios parciales.");
            }
            catch (Exception ex)
            {
                AddLine("error", "Error al actualizar: " + ex.Message);
            }
            finally { TerminarOperacionGit(); }
        }

        private void comprobarCambiosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnComprobar_Click(sender, e);
        }

        private void actualizarAOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnActualizar_Click(sender, e);
        }

        private void descartarCambiosLocalesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnDescartar_Click(sender, e);
        }

        private void cambiarDeRamaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CambiarRama();
        }

        private async void VerCommitsRecientes()
        {
            if (operacionGitCts != null) return;
            lvCambios.Items.Clear();
            AddLine("info", "Consultando los últimos commits...");
            var token = IniciarOperacionGit();
            var carpeta = repoPath;
            try
            {
                if (string.IsNullOrWhiteSpace(carpeta) || !Directory.Exists(carpeta))
                    throw new DirectoryNotFoundException("Selecciona primero un repositorio válido.");
                var resultado = await GitProcessRunner.RunAsync(carpeta, token, "log", "--oneline", "-10");
                if (resultado.ExitCode != 0)
                {
                    AddLine("error", "No se pudo consultar el historial: " + resultado.Error);
                    return;
                }
                if (string.IsNullOrWhiteSpace(resultado.Output))
                {
                    AddLine("info", "No hay commits en el repositorio.");
                    return;
                }
                AddLine("info", "Últimos 10 commits:");
                AddSeparator();
                foreach (var linea in resultado.Output.Split('\n'))
                    if (!string.IsNullOrWhiteSpace(linea)) AddLine("file", linea.Trim());
            }
            catch (OperationCanceledException)
            {
                AddLine("warning", "Consulta del historial cancelada.");
            }
            catch (Exception ex)
            {
                AddLine("error", "Error al consultar el historial: " + ex.Message);
            }
            finally { TerminarOperacionGit(); }
        }

        private async void SubirCambios()
        {
            if (operacionGitCts != null || preparandoOperacionGit) return;
            lvCambios.Items.Clear();

            // El diálogo de confirmación se muestra antes de iniciar la operación cancelable.
            // No se modifican estos controles preexistentes; en esta fase solo cambia el motor Git.
            if (string.IsNullOrWhiteSpace(repoPath) || !Directory.Exists(repoPath))
            {
                AddLine("error", "Selecciona primero una carpeta de repositorio válida.");
                return;
            }
            // Consultas de solo lectura sin token: como antes, esta fase no es cancelable.
            var carpetaConsulta = repoPath;
            System.Collections.Generic.IReadOnlyList<GitCommitFileSelection.Item> archivos;
            (int ExitCode, string Output, string Error) remoto;
            preparandoOperacionGit = true;
            try
            {
                (int ExitCode, string Output, string Error) statusCmd;
                try
                {
                    statusCmd = await GitProcessRunner.RunAsync(carpetaConsulta, CancellationToken.None,
                        "status", "--porcelain=v1", "-z", "--untracked-files=all");
                }
                catch (Exception ex)
                {
                    if (!IsDisposed) AddLine("error", "No se pudo consultar el repositorio: " + ex.Message);
                    return;
                }
                if (!ConsultaPreviaVigente(carpetaConsulta)) return;
                if (statusCmd.ExitCode != 0)
                {
                    AddLine("error", "No se pudo consultar el repositorio: " + statusCmd.Error);
                    return;
                }
                if (string.IsNullOrWhiteSpace(statusCmd.Output))
                {
                    await PublicarRamaSinCambiosAsync();
                    return;
                }

                try { archivos = GitCommitFileSelection.Parsear(statusCmd.Output); }
                catch (FormatException ex)
                {
                    AddLine("error", "No se pudo interpretar la lista de archivos: " + ex.Message);
                    return;
                }
                // Sin origin legible el diálogo recibe "", igual que cuando git devuelve error.
                try
                {
                    remoto = await GitProcessRunner.RunAsync(carpetaConsulta, CancellationToken.None,
                        "remote", "get-url", "origin");
                }
                catch (Exception) { remoto = (-1, "", ""); }
                if (!ConsultaPreviaVigente(carpetaConsulta)) return;
            }
            finally { preparandoOperacionGit = false; }
            string mensajeCommit;
            string[] rutasSeleccionadas;
            using (var dialogo = new FrmMensajeCommit(archivos, config.ModoOscuro,
                remoto.ExitCode == 0 ? remoto.Output.Trim() : "", repoPath,
                config.OllamaActivo ? new OllamaAjustes(config.OllamaServidor, config.OllamaModelo, config.OllamaEstilo, config.OllamaIdioma) : null))
            {
                if (ReviewNavigation.Mostrar(this, dialogo) != DialogResult.OK)
                {
                    AddLine("info", "Subida cancelada antes de crear el commit.");
                    return;
                }
                mensajeCommit = dialogo.Mensaje;
                rutasSeleccionadas = dialogo.ArchivosSeleccionados;
                if (string.IsNullOrWhiteSpace(mensajeCommit))
                {
                    FrmDialogoTematico.Mostrar(this, "Escribe un mensaje para el commit.",
                        "Mensaje necesario", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            var token = IniciarOperacionGit();
            var carpeta = repoPath;
            bool commitCreado = false;
            try
            {
                AddLine("info", "Preparando únicamente los archivos seleccionados...");
                // git reset solo modifica el índice, no borra cambios del disco.
                // Necesario para que un archivo ya preparado pero desmarcado no entre en el commit.
                var limpiarIndice = await GitProcessRunner.RunAsync(carpeta, token, "reset", "--mixed", "-q");
                if (limpiarIndice.ExitCode != 0)
                {
                    AddLine("error", "No se pudo preparar la selección: " + limpiarIndice.Error);
                    return;
                }
                var add = await GitProcessRunner.AddSelectedAsync(carpeta, token, rutasSeleccionadas);
                if (add.ExitCode != 0)
                {
                    AddLine("error", "Error al agregar archivos: " + add.Error);
                    return;
                }

                AddLine("info", "Creando commit...");
                // El índice contiene exclusivamente la selección; admite altas, borrados y renombrados.
                var commit = await GitProcessRunner.RunAsync(carpeta, token, "commit", "-m", mensajeCommit);
                if (commit.ExitCode != 0)
                {
                    AddLine("error", "Error al crear commit: " + commit.Error + commit.Output);
                    return;
                }
                commitCreado = true;
                AddLine("success", "Commit local creado.");

                AddLine("info", "Subiendo a GitHub...");
                var ramaPendiente = await GitProcessRunner.RamaSinSeguimientoAsync(carpeta, token);
                if (ramaPendiente != null && !ConfirmarPublicacionRama(ramaPendiente))
                {
                    AddLine("info", "Publicación cancelada. El commit local se conserva.");
                    return;
                }
                var push = await GitProcessRunner.RunAsync(carpeta, token, ramaPendiente == null
                    ? new[] { "push" } : GitProcessRunner.ArgumentosPublicarRama(ramaPendiente));
                RegistrarComprobacionRemota(push.ExitCode == 0);
                if (push.ExitCode != 0)
                {
                    MostrarErrorPush(push.ExitCode, push.Output, push.Error);
                    AddLine("warning", "El commit local se conserva. Podrás volver a subirlo.");
                    return;
                }
                AddLine("success", "Cambios subidos correctamente.");
            }
            catch (OperationCanceledException)
            {
                AddLine("warning", commitCreado
                    ? "Subida cancelada: el commit local se conserva. Comprueba si el push llegó al remoto antes de repetir."
                    : "Operación cancelada antes de confirmar un commit. Comprueba git status: podrían quedar archivos preparados.");
            }
            catch (Exception ex)
            {
                AddLine("error", "Error al subir cambios. Consulta el detalle.");
                using (var error = new FrmErrorGit("Error al subir cambios", GitErrorDiagnostic.OcultarCredenciales(ex.Message), config.ModoOscuro))
                    error.ShowDialog(this);
                if (commitCreado) AddLine("warning", "El commit local se conserva.");
            }
            finally { TerminarOperacionGit(); }
        }

        // Mientras Git respondía la ventana seguía activa: pudo cerrarse, empezar otra
        // operación o cambiarse de repositorio. Solo se sigue con el mismo repositorio.
        private bool ConsultaPreviaVigente(string carpeta)
        {
            if (IsDisposed || operacionGitCts != null) return false;
            if (string.Equals(repoPath, carpeta, StringComparison.Ordinal)) return true;
            AddLine("info", "Operación cancelada antes de empezar.");
            return false;
        }

        private bool ConfirmarPublicacionRama(string rama, GitProcessRunner.SubidaPendiente pendiente = null)
        {
            string texto = pendiente != null
                ? $"La rama '{rama}' tiene {pendiente.Adelantados} commit(s) pendiente(s) según el seguimiento local. ¿Subir a {pendiente.Remoto}/{pendiente.Destino.Substring("refs/heads/".Length)} sin crear otro commit ni forzar la subida?"
                : $"La rama '{rama}' no tiene seguimiento remoto. ¿Publicarla en origin y configurar su upstream? No se forzará la subida.";
            using var ventana = new Form
            {
                Text = pendiente == null ? "Publicar rama" : "Subir commits pendientes", Font = Font, Icon = Icon, StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false,
                ShowInTaskbar = false, AutoScaleMode = AutoScaleMode.Font, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink
            };
            var panel = new TableLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1, RowCount = 2, Padding = new Padding(16), Dock = DockStyle.Fill };
            var mensaje = new Label { Text = texto, AutoSize = true, MaximumSize = new System.Drawing.Size(480, 0), UseMnemonic = false, Margin = new Padding(0, 0, 0, 16) };
            var botones = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill, WrapContents = false };
            var cancelar = new Button { Name = "btnCancelarPublicarRama", Text = "Cancelar", DialogResult = DialogResult.No, Width = 120, Height = 32, FlatStyle = FlatStyle.Flat };
            var aceptar = new Button { Name = "btnConfirmarPublicarRama", Text = pendiente == null ? "Publicar" : "Subir", DialogResult = DialogResult.Yes, Width = 120, Height = 32, FlatStyle = FlatStyle.Flat };
            botones.Controls.Add(cancelar); botones.Controls.Add(aceptar);
            panel.Controls.Add(mensaje, 0, 0); panel.Controls.Add(botones, 0, 1);
            ventana.Controls.Add(panel);
            ventana.AcceptButton = cancelar; ventana.CancelButton = cancelar;
            TemaConfiguracion.Aplicar(ventana, config.ModoOscuro);
            TemaControlesOscuro.Aplicar(ventana, config.ModoOscuro);
            IconosBotonesSecundarios.Aplicar(ventana, PreferenciasIconos.Cargar(IconosPersonalizadosVentana.Ruta), "FrmAOgodot");
            using var ayuda = new AyudaEmergente(config.ModoOscuro);
            ayuda.SetToolTip(aceptar, pendiente == null ? "Publica la rama en origin y configura su seguimiento sin forzar la subida." : "Envía los commits existentes a la rama de seguimiento, sin crear otro commit ni forzar la subida.", pendiente == null ? "Publicar rama" : "Subir commits pendientes");
            ayuda.SetToolTip(cancelar, "Conserva los commits locales y cancela la publicación.", "Cancelar");
            ventana.Shown += (_, _) => { ventana.ActiveControl = cancelar; cancelar.Focus(); };
            return ventana.ShowDialog(this) == DialogResult.Yes;
        }

        private async Task PublicarRamaSinCambiosAsync()
        {
            var carpeta = repoPath;
            var token = IniciarOperacionGit();
            try
            {
                var rama = await GitProcessRunner.RamaSinSeguimientoAsync(carpeta, token);
                GitProcessRunner.SubidaPendiente pendiente = null;
                if (rama == null)
                {
                    pendiente = await GitProcessRunner.ConsultarSubidaPendienteAsync(carpeta, token);
                    if (pendiente == null)
                    {
                        AddLine("warning", "No hay cambios locales. No se pudo determinar un seguimiento remoto válido para subir commits.");
                        return;
                    }
                    if (pendiente.Atrasados > 0)
                    {
                        AddLine("warning", "La rama tiene commits remotos pendientes según el seguimiento local. Comprueba y actualiza antes de subir.");
                        return;
                    }
                    if (pendiente.Adelantados == 0)
                    {
                        AddLine("info", "No hay cambios locales ni commits pendientes de subir según el seguimiento local.");
                        return;
                    }
                }
                if (!ConfirmarPublicacionRama(rama ?? pendiente!.Rama, pendiente))
                {
                    AddLine("info", "Subida cancelada. Los commits locales se conservan.");
                    return;
                }
                token.ThrowIfCancellationRequested();
                if (pendiente != null && pendiente != await GitProcessRunner.ConsultarSubidaPendienteAsync(carpeta, token))
                {
                    AddLine("warning", "La rama o su seguimiento ha cambiado. Comprueba el estado antes de repetir la subida.");
                    return;
                }
                var push = await GitProcessRunner.RunAsync(carpeta, token, pendiente != null
                    ? pendiente.Argumentos() : GitProcessRunner.ArgumentosPublicarRama(rama!));
                RegistrarComprobacionRemota(push.ExitCode == 0);
                if (push.ExitCode != 0)
                {
                    MostrarErrorPush(push.ExitCode, push.Output, push.Error);
                    AddLine("warning", "Los commits locales se conservan.");
                }
                else
                    AddLine("success", pendiente == null ? "Rama publicada y seguimiento remoto configurado." : "Commits pendientes subidos correctamente, sin crear otro commit.");
            }
            catch (OperationCanceledException)
            {
                AddLine("warning", "Publicación cancelada. Comprueba el remoto antes de repetir; los commits locales se conservan.");
            }
            catch (Exception ex)
            {
                using var dialogo = new FrmErrorGit("Error al publicar rama", GitErrorDiagnostic.OcultarCredenciales(ex.Message), config.ModoOscuro);
                dialogo.ShowDialog(this);
            }
            finally { TerminarOperacionGit(); }
        }

        private void MostrarErrorPush(int codigo, string salida, string error)
        {
            AddLine("error", $"Error al hacer push (código {codigo}): {GitErrorDiagnostic.Clasificar(error + "\n" + salida)}.");
            using var dialogo = new FrmErrorGit("Error al hacer push", GitErrorDiagnostic.Formatear(codigo, salida, error), config.ModoOscuro);
            dialogo.ShowDialog(this);
        }

        private void verCommitsNuevosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VerCommits();
        }
    }
}
