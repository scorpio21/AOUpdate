#nullable enable
using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    public static class PublicacionProyectoGit
    {
        public sealed record Estado(bool Inicializar, bool Gitignore, bool PrimerCommit, bool Remoto, bool Publicar, string Siguiente);
        public static Estado Pasos(ProyectoLocalGit.Estado tipo, bool ramaActiva, bool gitignore, bool commit, bool sinRemotos, bool originGitHub, bool publicado)
        {
            if (tipo == ProyectoLocalGit.Estado.SinGit) return new(true, false, false, false, false, "3. Inicializar Git.");
            if (tipo != ProyectoLocalGit.Estado.Repositorio || !ramaActiva) return new(false, false, false, false, false, "Selecciona la raíz de un repositorio con rama activa.");
            return new(false, !gitignore, !commit && gitignore, commit && sinRemotos, commit && originGitHub && !publicado,
                !gitignore && !commit ? "4. Crear .gitignore." : !commit ? "5. Primer commit." : sinRemotos ? "6. Crear o conectar remoto." : publicado ? "7. Publicación verificada." : originGitHub ? "7. Verificar y publicar en GitHub." : "Revisa los remotos configurados; no se modificarán.");
        }
        public static bool EsUrlGitHub(string url) => Regex.IsMatch(url, @"\Ahttps://github\.com/[A-Za-z0-9-]+/[A-Za-z0-9._-]+\.git\z", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);
        public static bool Coincide(string referencias, string rama, string sha)
        {
            foreach (var linea in referencias.Split('\n', StringSplitOptions.RemoveEmptyEntries))
                if (linea.TrimEnd('\r') == sha + "\trefs/heads/" + rama) return true;
            return false;
        }
        public static async Task<string> GitAsync(string carpeta, CancellationToken ct, params string[] args)
        {
            var r = await GitProcessRunner.RunAsync(carpeta, ct, args).ConfigureAwait(false);
            if (r.ExitCode != 0) throw new InvalidOperationException(GitErrorDiagnostic.OcultarCredenciales(r.Error + "\n" + r.Output));
            return r.Output.Trim();
        }
        public static async Task<string> OriginAsync(string carpeta, CancellationToken ct)
        {
            var r = await GitAsync(carpeta, ct, "remote", "get-url", "--all", "origin").ConfigureAwait(false);
            var p = await GitAsync(carpeta, ct, "remote", "get-url", "--push", "--all", "origin").ConfigureAwait(false);
            if (!EsUrlGitHub(r) || !string.Equals(r, p, StringComparison.Ordinal)) throw new InvalidOperationException("origin debe tener una única URL HTTPS de GitHub, igual para lectura y escritura, sin credenciales incrustadas.");
            return r;
        }
        public sealed record Plan(string Carpeta, string Rama, string Sha, string Url);
        public static async Task<Plan> PrepararAsync(string carpeta, CancellationToken ct)
        {
            var r = await ProyectoLocalGit.InspeccionarAsync(carpeta, ct).ConfigureAwait(false);
            if (r.Tipo != ProyectoLocalGit.Estado.Repositorio || r.Rama == "HEAD separado" || string.IsNullOrWhiteSpace(r.Rama) || r.Remotos.Trim() != "origin") throw new InvalidOperationException("Se requiere la raíz Git, rama activa y únicamente origin.");
            var sha = await GitAsync(r.Carpeta, ct, "rev-parse", "--verify", "HEAD").ConfigureAwait(false);
            var url = await OriginAsync(r.Carpeta, ct).ConfigureAwait(false);
            var mirror = await GitProcessRunner.RunAsync(r.Carpeta, ct, "config", "--bool", "--get", "remote.origin.mirror").ConfigureAwait(false);
            if (mirror.ExitCode != 1 && (mirror.ExitCode != 0 || mirror.Output.Trim() != "false")) throw new InvalidOperationException("Configuración mirror no permitida.");
            var estado = await GitAsync(r.Carpeta, ct, "status", "--porcelain", "--untracked-files=no").ConfigureAwait(false);
            if (estado.Length != 0) throw new InvalidOperationException("Hay cambios en archivos rastreados o preparados. Revísalos antes de publicar.");
            var refs = await GitAsync(r.Carpeta, ct, "ls-remote", "--refs", "origin").ConfigureAwait(false);
            ExigirVacio(refs);
            return new(r.Carpeta, r.Rama, sha, url);
        }
        public static void ExigirVacio(string referencias)
        {
            if (!string.IsNullOrWhiteSpace(referencias)) throw new InvalidOperationException("El remoto no está vacío. No se realizará el primer push.");
        }
        public static string[] ArgumentosPush(Plan plan) => new[] { "push", "--no-force", "--no-follow-tags", "--recurse-submodules=no", "origin", plan.Sha + ":refs/heads/" + plan.Rama };
        public static async Task PublicarAsync(Plan plan, CancellationToken ct)
        {
            var actual = await PrepararAsync(plan.Carpeta, ct).ConfigureAwait(false);
            if (actual != plan) throw new InvalidOperationException("El proyecto cambió después de la confirmación. No se realizará push.");
            // Ref explícita y sin fuerza; no se publican tags ni otras ramas.
            await GitAsync(plan.Carpeta, ct, ArgumentosPush(plan)).ConfigureAwait(false);
            var refs = await GitAsync(plan.Carpeta, ct, "ls-remote", "--refs", "origin").ConfigureAwait(false);
            if (!Coincide(refs, plan.Rama, plan.Sha)) throw new InvalidOperationException("No se pudo confirmar el commit remoto. Comprueba GitHub antes de repetir.");
            // Establecer seguimiento explícitamente después de verificar.
            await GitAsync(plan.Carpeta, ct, "config", "branch." + plan.Rama + ".remote", "origin").ConfigureAwait(false);
            await GitAsync(plan.Carpeta, ct, "config", "branch." + plan.Rama + ".merge", "refs/heads/" + plan.Rama).ConfigureAwait(false);
        }
        public static string RutaPreferencia => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AOUpdate", "publicacion-carpeta.txt");
        public static string RecuperarCarpeta(string alternativa)
        {
            try { var ruta = File.ReadAllText(RutaPreferencia); if (Directory.Exists(ruta)) return ruta; } catch (IOException) { } catch (UnauthorizedAccessException) { }
            return Directory.Exists(alternativa) ? alternativa : string.Empty;
        }
        public static void RecordarCarpeta(string ruta)
        {
            try { Directory.CreateDirectory(Path.GetDirectoryName(RutaPreferencia)!); File.WriteAllText(RutaPreferencia, ruta); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
    }
}
