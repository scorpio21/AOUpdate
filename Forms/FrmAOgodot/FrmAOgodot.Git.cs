using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmAOgodot : Form
    {
        private ToolStripMenuItem subirCambiosToolStripMenuItem;
        private ToolStripMenuItem verCommitsRecientesToolStripMenuItem;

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

            using (var form = new Form())
            {
                form.Text = "Crear repo en GitHub";
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.StartPosition = FormStartPosition.CenterParent;
                form.ClientSize = new System.Drawing.Size(520, 240);
                form.MinimizeBox = false;
                form.MaximizeBox = false;
                form.ShowInTaskbar = false;

                var lblNombre = new Label();
                lblNombre.Text = "Nombre del repositorio:";
                lblNombre.SetBounds(12, 12, 200, 20);

                var txtNombre = new TextBox();
                txtNombre.SetBounds(12, 35, 490, 27);

                var lblToken = new Label();
                lblToken.Text = "Token (PAT) de GitHub:";
                lblToken.SetBounds(12, 70, 200, 20);

                var txtToken = new TextBox();
                txtToken.SetBounds(12, 93, 490, 27);
                txtToken.UseSystemPasswordChar = true;
                if (configGit.RecordarToken && !string.IsNullOrWhiteSpace(configGit.TokenCifrado))
                {
                    txtToken.Text = ConfigGit.Descifrar(configGit.TokenCifrado, configGit.Salt);
                }

                var rbPublico = new RadioButton();
                rbPublico.Text = "Público";
                rbPublico.SetBounds(12, 130, 100, 24);
                rbPublico.Checked = true;

                var rbPrivado = new RadioButton();
                rbPrivado.Text = "Privado";
                rbPrivado.SetBounds(120, 130, 100, 24);

                var chkRecordar = new CheckBox();
                chkRecordar.Text = "Recordar token (se guarda cifrado)";
                chkRecordar.SetBounds(12, 160, 300, 24);
                chkRecordar.Checked = configGit.RecordarToken;

                var btnAceptar = new Button();
                btnAceptar.Text = "Crear";
                btnAceptar.SetBounds(312, 190, 90, 32);
                btnAceptar.DialogResult = DialogResult.OK;

                var btnCancelar = new Button();
                btnCancelar.Text = "Cancelar";
                btnCancelar.SetBounds(412, 190, 90, 32);
                btnCancelar.DialogResult = DialogResult.Cancel;

                form.Controls.AddRange(new Control[]
                {
                    lblNombre, txtNombre,
                    lblToken, txtToken,
                    rbPublico, rbPrivado,
                    chkRecordar,
                    btnAceptar, btnCancelar
                });

                form.AcceptButton = btnAceptar;
                form.CancelButton = btnCancelar;

                var resultado = form.ShowDialog(this);
                if (resultado != DialogResult.OK)
                    return false;

                var nombre = (txtNombre.Text ?? string.Empty).Trim();
                var token = (txtToken.Text ?? string.Empty).Trim();

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    MessageBox.Show("Debes ingresar un nombre de repositorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (string.IsNullOrWhiteSpace(token))
                {
                    MessageBox.Show("Debes ingresar un token (PAT) de GitHub.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                // Guardar preferencia de recordar y token cifrado
                configGit.RecordarToken = chkRecordar.Checked;
                if (chkRecordar.Checked)
                {
                    configGit.TokenCifrado = ConfigGit.Cifrar(token, configGit.Salt);
                }
                else
                {
                    configGit.TokenCifrado = string.Empty;
                }
                configGit.Guardar();

                datos = new DatosRepoGitHub
                {
                    NombreRepo = nombre,
                    EsPrivado = rbPrivado.Checked,
                    Token = token
                };

                return true;
            }
        }

        private static (int ExitCode, string Output, string Error) EjecutarCmd(string argumentos, string workingDirectory)
        {
            var psi = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/C chcp 65001 > nul && " + argumentos,
                WorkingDirectory = workingDirectory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            psi.StandardOutputEncoding = Encoding.UTF8;
            psi.StandardErrorEncoding = Encoding.UTF8;

            var p = Process.Start(psi);
            string output = p.StandardOutput.ReadToEnd();
            string error = p.StandardError.ReadToEnd();
            p.WaitForExit();
            return (p.ExitCode, output, error);
        }

        private static bool ExisteGitEnPath()
        {
            try
            {
                var resultado = EjecutarCmd("git --version", Environment.CurrentDirectory);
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

        private bool CrearRepoGitHubYPublicar(string owner, string carpeta, DatosRepoGitHub datos)
        {
            AddLine("info", "Creando repositorio en GitHub...");
            AddSeparator();

            using (var http = new HttpClient())
            {
                http.BaseAddress = new Uri("https://api.github.com/");
                http.DefaultRequestHeaders.UserAgent.ParseAdd("AOUpdate");
                http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
                http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", datos.Token);

                var payload = new
                {
                    name = datos.NombreRepo,
                    @private = datos.EsPrivado
                };

                var json = JsonSerializer.Serialize(payload);
                using (var content = new StringContent(json, Encoding.UTF8, "application/json"))
                {
                    var respuesta = http.PostAsync("user/repos", content).GetAwaiter().GetResult();
                    var cuerpo = respuesta.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                    if (!respuesta.IsSuccessStatusCode)
                    {
                        AddLine("error", "No se pudo crear el repo en GitHub.");
                        AddLine("error", ((int)respuesta.StatusCode) + " " + respuesta.ReasonPhrase);
                        if (!string.IsNullOrWhiteSpace(cuerpo))
                            AddLine("error", cuerpo);
                        return false;
                    }

                    AddLine("success", "Repositorio creado en GitHub correctamente.");
                }
            }

            string urlRepo = "https://github.com/" + owner + "/" + datos.NombreRepo + ".git";
            AddLine("info", "URL: " + urlRepo);
            AddSeparator();

            if (!Directory.Exists(carpeta))
            {
                AddLine("error", "La carpeta seleccionada no existe.");
                return false;
            }

            string carpetaGit = Path.Combine(carpeta, ".git");
            if (Directory.Exists(carpetaGit))
            {
                AddLine("warning", "La carpeta ya tiene un repositorio (.git). Se intentará usarlo.");
            }
            else
            {
                var init = EjecutarCmd("git init", carpeta);
                if (init.ExitCode != 0)
                {
                    AddLine("error", "Error ejecutando 'git init'.");
                    if (!string.IsNullOrWhiteSpace(init.Error))
                        AddLine("error", init.Error);
                    return false;
                }
            }

            EjecutarCmd("git add .", carpeta);
            EjecutarCmd("git commit -m \"Inicial\"", carpeta);
            EjecutarCmd("git branch -M main", carpeta);

            var remoteAdd = EjecutarCmd("git remote add origin \"" + urlRepo + "\"", carpeta);
            if (remoteAdd.ExitCode != 0)
            {
                var remoteSet = EjecutarCmd("git remote set-url origin \"" + urlRepo + "\"", carpeta);
                if (remoteSet.ExitCode != 0)
                {
                    AddLine("error", "No se pudo configurar el remote 'origin'.");
                    if (!string.IsNullOrWhiteSpace(remoteSet.Error))
                        AddLine("error", remoteSet.Error);
                    return false;
                }
            }

            AddLine("info", "Subiendo a GitHub (git push)...");
            AddLine("warning", "Si GitHub te pide credenciales, ingresa tu usuario y usa el PAT como contraseña.");

            var push = EjecutarCmd("git push -u origin main", carpeta);
            if (push.ExitCode != 0)
            {
                AddLine("error", "No se pudo hacer push.");
                if (!string.IsNullOrWhiteSpace(push.Error))
                    AddLine("error", push.Error);
                else if (!string.IsNullOrWhiteSpace(push.Output))
                    AddLine("error", push.Output);
                return false;
            }

            AddLine("success", "Repositorio publicado en GitHub correctamente.");
            return true;
        }

        private void crearRepoEnGitHubToolStripMenuItem_Click(object sender, EventArgs e)
        {
            lvCambios.Items.Clear();

            if (!ExisteGitEnPath())
            {
                AddLine("error", "Git no está instalado o no está en PATH.");
                return;
            }

            if (!TryElegirCarpeta("Selecciona la carpeta que quieres subir a GitHub", repoPath, out var carpeta))
            {
                AddLine("info", "Operación cancelada por el usuario.");
                return;
            }

            if (!TryPedirDatosRepoGitHub(out var datos))
            {
                AddLine("info", "Operación cancelada por el usuario.");
                return;
            }

            var confirmacion = MessageBox.Show(
                "Se creará un repositorio en GitHub y se subirá el contenido de:\n\n" + carpeta + "\n\n¿Continuar?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2
            );

            if (confirmacion != DialogResult.Yes)
            {
                AddLine("info", "Operación cancelada por el usuario.");
                return;
            }

            MostrarProgreso();
            try
            {
                bool ok = CrearRepoGitHubYPublicar("scorpio21", carpeta, datos);
                if (ok)
                {
                    repoPath = carpeta;
                    config.RutaRepo = repoPath;
                    config.Guardar();
                    ActualizarInfoRepo();
                }
            }
            finally
            {
                OcultarProgreso();
            }
        }

        private string ElegirRama()
        {
            using (var form = new Form())
            {
                form.Text = "Cambiar de rama";
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.StartPosition = FormStartPosition.CenterParent;
                form.ClientSize = new System.Drawing.Size(360, 140);
                form.MinimizeBox = false;
                form.MaximizeBox = false;
                form.ShowInTaskbar = false;

                var lbl = new Label();
                lbl.Text = "Selecciona la rama:";
                lbl.SetBounds(12, 12, 330, 20);

                var btnMain = new Button();
                btnMain.Text = "MAIN";
                btnMain.SetBounds(12, 50, 100, 32);

                var btnAOLibre = new Button();
                btnAOLibre.Text = "AOLIBRE";
                btnAOLibre.SetBounds(124, 50, 100, 32);

                var btnCancelar = new Button();
                btnCancelar.Text = "Cancelar";
                btnCancelar.SetBounds(236, 50, 100, 32);
                btnCancelar.DialogResult = DialogResult.Cancel;

                string ramaSeleccionada = null;
                btnMain.Click += (s, e) => { ramaSeleccionada = "main"; form.DialogResult = DialogResult.OK; };
                btnAOLibre.Click += (s, e) => { ramaSeleccionada = "aolibre"; form.DialogResult = DialogResult.OK; };

                form.Controls.AddRange(new Control[] { lbl, btnMain, btnAOLibre, btnCancelar });
                form.AcceptButton = btnMain;
                form.CancelButton = btnCancelar;

                var resultado = form.ShowDialog(this);
                if (resultado != DialogResult.OK)
                    return null;

                return ramaSeleccionada;
            }
        }

        private void CambiarRama()
        {
            lvCambios.Items.Clear();
            string rama = ElegirRama();
            if (string.IsNullOrWhiteSpace(rama))
            {
                AddLine("info", "Operación cancelada por el usuario.");
                Log("Cambio de rama cancelado por el usuario.");
                return;
            }

            Log("Cambio de rama solicitado: " + rama);
            MostrarProgreso();

            var psi = new ProcessStartInfo();
            psi.FileName = "cmd.exe";
            psi.Arguments = "/C git checkout " + rama;
            psi.WorkingDirectory = repoPath;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;

            var p = Process.Start(psi);
            string output = p.StandardOutput.ReadToEnd();
            string error = p.StandardError.ReadToEnd();
            p.WaitForExit();

            OcultarProgreso();
            lvCambios.Items.Clear();

            if (!string.IsNullOrWhiteSpace(error))
            {
                AddLine("error", error);
            }
            else
            {
                AddLine("success", "Cambiado a la rama: " + rama);
                if (!string.IsNullOrWhiteSpace(output))
                {
                    AddSeparator();
                    foreach (var linea in output.Split('\n'))
                        if (!string.IsNullOrWhiteSpace(linea))
                            AddLine("info", linea.Trim());
                }
            }
        }

        private void VerCommits()
        {
            lvCambios.Items.Clear();
            Log("Consulta de commits nuevos realizada.");

            var fetch = EjecutarCmd("git fetch --prune", repoPath);
            if (!string.IsNullOrWhiteSpace(fetch.Error))
            {
                AddLine("error", fetch.Error);
                return;
            }

            var rama = EjecutarCmd("git rev-parse --abbrev-ref HEAD", repoPath);
            if (!string.IsNullOrWhiteSpace(rama.Error))
            {
                AddLine("error", rama.Error);
                return;
            }

            var ramaActual = (rama.Output ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(ramaActual))
            {
                AddLine("warning", "No se pudo determinar la rama actual.");
                return;
            }

            var referenciaRemota = "origin/" + ramaActual;
            var resultado = EjecutarCmd("git log --oneline HEAD.." + referenciaRemota, repoPath);
            if (!string.IsNullOrWhiteSpace(resultado.Error))
            {
                AddLine("error", resultado.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(resultado.Output))
            {
                AddLine("info", "No hay commits nuevos.");
                return;
            }

            AddLine("info", "Commits nuevos:");
            AddSeparator();

            foreach (var linea in resultado.Output.Split('\n'))
                if (!string.IsNullOrWhiteSpace(linea))
                    AddLine("file", linea.Trim());
        }

        private void btnDescartar_Click(object sender, EventArgs e)
        {
            lvCambios.Items.Clear();
            var confirmacion = MessageBox.Show(
                "Vas a DESCARTAR cambios locales.\n\nEsto ejecutará:\n- git restore .\n- git clean -fd\n\nATENCIÓN: 'git clean -fd' puede borrar archivos y carpetas NO versionados.\n\n¿Quieres continuar?",
                "Confirmar descarte de cambios",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2
            );

            if (confirmacion != DialogResult.Yes)
            {
                AddLine("info", "Operación cancelada por el usuario.");
                Log("Operación de descarte cancelada por el usuario.");
                return;
            }

            Log("Cambios locales descartados.");

            AddLine("warning", "Descartando cambios locales...");
            AddSeparator();
            MostrarProgreso();

            var psi = new ProcessStartInfo();
            psi.FileName = "cmd.exe";
            psi.Arguments = "/C git restore . && git clean -fd";
            psi.WorkingDirectory = repoPath;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;

            var p = Process.Start(psi);
            string output = p.StandardOutput.ReadToEnd();
            string error = p.StandardError.ReadToEnd();
            p.WaitForExit();

            OcultarProgreso();

            if (!string.IsNullOrWhiteSpace(error))
            {
                AddLine("error", "ERROR:");
                AddLine("error", error);
            }
            else
            {
                AddLine("success", "Cambios locales descartados correctamente.");
                AddLine("info", "Vuelve a pulsar 'Comprobar Cambios' para verificar.");
            }
        }

        private void btnComprobar_Click(object sender, EventArgs e)
        {
            Log("DEBUG: btnComprobar_Click llamado.");
            lvCambios.Items.Clear();
            Log("Comprobación de cambios ejecutada.");

            var fetch = EjecutarCmd("git fetch --prune", repoPath);
            if (!string.IsNullOrWhiteSpace(fetch.Error))
            {
                AddLine("error", fetch.Error);
                return;
            }

            var psiBranch = new ProcessStartInfo();
            psiBranch.FileName = "cmd.exe";
            psiBranch.Arguments = "/C git rev-parse --abbrev-ref HEAD";
            psiBranch.WorkingDirectory = repoPath;
            psiBranch.RedirectStandardOutput = true;
            psiBranch.RedirectStandardError = true;
            psiBranch.UseShellExecute = false;
            psiBranch.CreateNoWindow = true;

            var pBranch = Process.Start(psiBranch);
            string branch = pBranch.StandardOutput.ReadToEnd().Trim();
            pBranch.WaitForExit();

            AddLine("info", "Rama actual: " + branch);
            AddSeparator();

            var psiAhead = new ProcessStartInfo();
            psiAhead.FileName = "cmd.exe";
            psiAhead.Arguments = "/C git rev-list --left-right --count origin/" + branch + "..." + branch;
            psiAhead.WorkingDirectory = repoPath;
            psiAhead.RedirectStandardOutput = true;
            psiAhead.RedirectStandardError = true;
            psiAhead.UseShellExecute = false;
            psiAhead.CreateNoWindow = true;

            var pAhead = Process.Start(psiAhead);
            string aheadOutput = pAhead.StandardOutput.ReadToEnd().Trim();
            pAhead.WaitForExit();

            if (!string.IsNullOrWhiteSpace(aheadOutput) && aheadOutput.Contains("\t"))
            {
                string[] parts = aheadOutput.Split('\t');
                int behind = int.Parse(parts[0]);
                int ahead = int.Parse(parts[1]);

                if (behind == 0 && ahead == 0)
                {
                    AddLine("success", "Estás sincronizado con origin/" + branch);
                }
                else
                {
                    if (behind > 0)
                        AddLine("warning", "Necesitas actualizar: " + behind + " commits detrás");

                    if (ahead > 0)
                        AddLine("warning", "Tienes commits locales: " + ahead + " por delante");
                }
            }
            else
            {
                AddLine("warning", "No se pudo determinar si estás adelantado o atrasado.");
            }

            AddSeparator();

            var psi = new ProcessStartInfo();
            psi.FileName = "cmd.exe";
            psi.Arguments = "/C git status --porcelain";
            psi.WorkingDirectory = repoPath;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;

            var p = Process.Start(psi);
            string output = p.StandardOutput.ReadToEnd();
            string error = p.StandardError.ReadToEnd();
            p.WaitForExit();

            if (!string.IsNullOrWhiteSpace(error))
            {
                AddLine("error", "ERROR:");
                AddLine("error", error);
                return;
            }

            if (string.IsNullOrWhiteSpace(output))
            {
                AddLine("success", "No hay cambios locales. Todo limpio.");
            }
            else
            {
                AddLine("warning", "Cambios locales detectados:");
                AddSeparator();

                string[] lineas = output.Split('\n');
                foreach (var linea in lineas)
                {
                    if (!string.IsNullOrWhiteSpace(linea))
                        AddLine("file", linea.Trim());
                }
            }
        }

        private async void btnActualizar_Click(object sender, EventArgs e)
        {
            Log("DEBUG: btnActualizar_Click llamado.");
            lvCambios.Items.Clear();
            Log("Actualización del repositorio ejecutada.");

            AddLine("info", "Actualizando repositorio...");
            AddSeparator();
            MostrarProgreso();
            Log("DEBUG: MostrarProgreso() llamado.");
            AddLine("info", "ProgressBar activado (marquee).");

            try
            {
                var resultado = await Task.Run(() =>
                {
                    try
                    {
                        string ramaActualLocal = string.Empty;
                        string shaAntesLocal = string.Empty;
                        string shaDespuesLocal = string.Empty;
                        string commitsAplicadosLocal = string.Empty;
                        string estadoLocal = string.Empty;
                        string salidaPullLocal = string.Empty;
                        string warningPullLocal = string.Empty;
                        string errorLocal = string.Empty;

                        var fetch = EjecutarCmd("git fetch --prune", repoPath);
                        if (fetch.ExitCode != 0)
                        {
                            errorLocal = !string.IsNullOrWhiteSpace(fetch.Error) ? fetch.Error : fetch.Output;
                            return (Ok: false, Rama: ramaActualLocal, ShaAntes: shaAntesLocal, ShaDespues: shaDespuesLocal, CommitsAplicados: commitsAplicadosLocal, Estado: estadoLocal, SalidaPull: salidaPullLocal, WarningPull: warningPullLocal, Error: errorLocal);
                        }

                        var rama = EjecutarCmd("git rev-parse --abbrev-ref HEAD", repoPath);
                        if (rama.ExitCode != 0)
                        {
                            errorLocal = !string.IsNullOrWhiteSpace(rama.Error) ? rama.Error : rama.Output;
                            return (Ok: false, Rama: ramaActualLocal, ShaAntes: shaAntesLocal, ShaDespues: shaDespuesLocal, CommitsAplicados: commitsAplicadosLocal, Estado: estadoLocal, SalidaPull: salidaPullLocal, WarningPull: warningPullLocal, Error: errorLocal);
                        }

                        ramaActualLocal = (rama.Output ?? string.Empty).Trim();

                        var headAntes = EjecutarCmd("git rev-parse HEAD", repoPath);
                        shaAntesLocal = (headAntes.Output ?? string.Empty).Trim();

                        var pull = EjecutarCmd("git pull", repoPath);
                        if (pull.ExitCode != 0)
                        {
                            errorLocal = !string.IsNullOrWhiteSpace(pull.Error) ? pull.Error : pull.Output;
                            return (Ok: false, Rama: ramaActualLocal, ShaAntes: shaAntesLocal, ShaDespues: shaDespuesLocal, CommitsAplicados: commitsAplicadosLocal, Estado: estadoLocal, SalidaPull: salidaPullLocal, WarningPull: warningPullLocal, Error: errorLocal);
                        }

                        salidaPullLocal = pull.Output ?? string.Empty;
                        warningPullLocal = pull.Error ?? string.Empty;

                        var headDespues = EjecutarCmd("git rev-parse HEAD", repoPath);
                        shaDespuesLocal = (headDespues.Output ?? string.Empty).Trim();

                        if (!string.IsNullOrWhiteSpace(shaAntesLocal) && !string.IsNullOrWhiteSpace(shaDespuesLocal) && !string.Equals(shaAntesLocal, shaDespuesLocal, StringComparison.OrdinalIgnoreCase))
                        {
                            var nuevos = EjecutarCmd("git log --oneline " + shaAntesLocal + ".." + shaDespuesLocal, repoPath);
                            commitsAplicadosLocal = nuevos.Output ?? string.Empty;
                        }

                        var status = EjecutarCmd("git status -sb", repoPath);
                        estadoLocal = status.Output ?? string.Empty;

                        return (Ok: true, Rama: ramaActualLocal, ShaAntes: shaAntesLocal, ShaDespues: shaDespuesLocal, CommitsAplicados: commitsAplicadosLocal, Estado: estadoLocal, SalidaPull: salidaPullLocal, WarningPull: warningPullLocal, Error: errorLocal);
                    }
                    catch (Exception ex)
                    {
                        return (Ok: false, Rama: string.Empty, ShaAntes: string.Empty, ShaDespues: string.Empty, CommitsAplicados: string.Empty, Estado: string.Empty, SalidaPull: string.Empty, WarningPull: string.Empty, Error: "Excepción interna: " + ex.Message);
                    }
                });

                if (!resultado.Ok)
                {
                    AddLine("error", "ERROR:");
                    if (!string.IsNullOrWhiteSpace(resultado.Error))
                        AddLine("error", resultado.Error);
                    Log("ERROR: " + resultado.Error);
                    return;
                }

                if (!string.IsNullOrWhiteSpace(resultado.Rama) && !string.IsNullOrWhiteSpace(resultado.ShaAntes))
                    AddLine("info", "Antes: " + resultado.Rama + " @ " + resultado.ShaAntes);

                if (!string.IsNullOrWhiteSpace(resultado.Rama) && !string.IsNullOrWhiteSpace(resultado.ShaDespues))
                    AddLine("info", "Después: " + resultado.Rama + " @ " + resultado.ShaDespues);

                AddSeparator();

                if (!string.IsNullOrWhiteSpace(resultado.ShaAntes) && !string.IsNullOrWhiteSpace(resultado.ShaDespues) && string.Equals(resultado.ShaAntes, resultado.ShaDespues, StringComparison.OrdinalIgnoreCase))
                {
                    AddLine("success", "Ya estabas actualizado. No hubo cambios en tu carpeta local.");
                }
                else
                {
                    AddLine("success", "Repositorio actualizado. Tu carpeta local cambió.");

                    if (!string.IsNullOrWhiteSpace(resultado.CommitsAplicados))
                    {
                        AddLine("info", "Commits aplicados:");
                        AddSeparator();
                        foreach (var linea in resultado.CommitsAplicados.Split('\n'))
                            if (!string.IsNullOrWhiteSpace(linea))
                                AddLine("file", linea.Trim());
                    }
                }

                AddSeparator();
                if (!string.IsNullOrWhiteSpace(resultado.Estado))
                {
                    AddLine("info", "Estado:");
                    foreach (var linea in resultado.Estado.Split('\n'))
                        if (!string.IsNullOrWhiteSpace(linea))
                            AddLine("info", linea.Trim());
                }

                if (!string.IsNullOrWhiteSpace(resultado.SalidaPull))
                {
                    AddSeparator();
                    AddLine("info", resultado.SalidaPull.Trim());
                }

                if (!string.IsNullOrWhiteSpace(resultado.WarningPull))
                {
                    AddSeparator();
                    AddLine("warning", resultado.WarningPull.Trim());
                }
            }
            catch (Exception ex)
            {
                AddLine("error", "Excepción en btnActualizar_Click: " + ex.Message);
                Log("Excepción en btnActualizar_Click: " + ex.Message);
            }
            finally
            {
                OcultarProgreso();
            }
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

        private void VerCommitsRecientes()
        {
            lvCambios.Items.Clear();
            Log("Consulta de commits recientes realizada.");

            var resultado = EjecutarCmd("git log --oneline -10", repoPath);
            if (!string.IsNullOrWhiteSpace(resultado.Error))
            {
                AddLine("error", resultado.Error);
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
                if (!string.IsNullOrWhiteSpace(linea))
                    AddLine("file", linea.Trim());
        }

        private void SubirCambios()
        {
            lvCambios.Items.Clear();
            
            // Primero comprobar si hay cambios
            var statusCmd = EjecutarCmd("git status --porcelain", repoPath);
            if (string.IsNullOrWhiteSpace(statusCmd.Output))
            {
                AddLine("info", "No hay cambios locales para subir.");
                Log("Intento de push sin cambios locales.");
                return;
            }

            // Pedir mensaje del commit
            string mensajeCommit;
            using (var form = new Form())
            {
                form.Text = "Subir cambios";
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.StartPosition = FormStartPosition.CenterParent;
                form.ClientSize = new System.Drawing.Size(450, 250);
                form.MinimizeBox = false;
                form.MaximizeBox = false;
                form.ShowInTaskbar = false;

                var lbl = new Label();
                lbl.Text = "Mensaje del commit:";
                lbl.SetBounds(12, 12, 420, 20);

                var txt = new TextBox();
                txt.SetBounds(12, 35, 420, 120);
                txt.Multiline = true;
                txt.ScrollBars = ScrollBars.Vertical;
                txt.Text = "feat: agregar opción Ver Commits Recientes en menú Git\n\n- Nueva función para mostrar últimos 10 commits del historial\n- Ejecuta git log --oneline -10\n- Icono de información azul para diferenciar\n- Actualización de README.md con nueva funcionalidad";

                var btnAceptar = new Button();
                btnAceptar.Text = "Subir";
                btnAceptar.SetBounds(270, 170, 80, 32);
                btnAceptar.DialogResult = DialogResult.OK;

                var btnCancelar = new Button();
                btnCancelar.Text = "Cancelar";
                btnCancelar.SetBounds(360, 170, 80, 32);
                btnCancelar.DialogResult = DialogResult.Cancel;

                form.Controls.AddRange(new Control[] { lbl, txt, btnAceptar, btnCancelar });
                form.AcceptButton = btnAceptar;
                form.CancelButton = btnCancelar;

                var resultado = form.ShowDialog(this);
                if (resultado != DialogResult.OK)
                {
                    AddLine("info", "Operación cancelada por el usuario.");
                    Log("Push cancelado por el usuario.");
                    return;
                }

                mensajeCommit = txt.Text?.Trim();
                if (string.IsNullOrWhiteSpace(mensajeCommit))
                    mensajeCommit = "Actualización " + DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            }

            Log("Iniciando push de cambios: " + mensajeCommit);
            MostrarProgreso();

            try
            {
                AddLine("info", "Agregando cambios...");
                var add = EjecutarCmd("git add .", repoPath);
                if (add.ExitCode != 0)
                {
                    AddLine("error", "Error al agregar archivos.");
                    if (!string.IsNullOrWhiteSpace(add.Error))
                        AddLine("error", add.Error);
                    return;
                }

                AddLine("info", "Creando commit...");
                var mensajeEscapado = mensajeCommit.Replace("\"", "\\\"").Replace("\n", "\\n");
                var commit = EjecutarCmd($"git commit -m \"{mensajeEscapado}\"", repoPath);
                if (commit.ExitCode != 0)
                {
                    AddLine("error", "Error al crear commit.");
                    if (!string.IsNullOrWhiteSpace(commit.Error))
                        AddLine("error", commit.Error);
                    return;
                }

                AddLine("info", "Subiendo a GitHub...");
                var push = EjecutarCmd("git push", repoPath);
                if (push.ExitCode != 0)
                {
                    AddLine("error", "Error al hacer push.");
                    if (!string.IsNullOrWhiteSpace(push.Error))
                        AddLine("error", push.Error);
                    else if (!string.IsNullOrWhiteSpace(push.Output))
                        AddLine("error", push.Output);
                    return;
                }

                AddLine("success", "Cambios subidos correctamente.");
                Log("Push completado exitosamente.");
            }
            finally
            {
                OcultarProgreso();
            }
        }

        private void verCommitsNuevosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            VerCommits();
        }
    }
}
