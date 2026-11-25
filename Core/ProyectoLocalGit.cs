using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    public static class ProyectoLocalGit
    {
        public enum Estado { SinGit, Repositorio, CarpetaInterior, RepositorioBare, NoVerificado }
        public sealed record Resultado(string Carpeta, Estado Tipo, string Raiz, string Rama, string Remotos, string Detalle);

        public static string ValidarCarpeta(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta)) throw new ArgumentException("Selecciona una carpeta local.");
            if (!Path.IsPathFullyQualified(ruta)) throw new ArgumentException("Selecciona una ruta absoluta.");
            var completa = Path.TrimEndingDirectorySeparator(Path.GetFullPath(ruta));
            if (!Directory.Exists(completa)) throw new DirectoryNotFoundException("La carpeta no existe o no es accesible.");
            if (string.Equals(Path.GetFileName(completa), ".git", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Selecciona la carpeta del proyecto, no su directorio .git.");
            return completa;
        }

        public static Task<Resultado> InspeccionarAsync(string ruta, CancellationToken token) =>
            InspeccionarAsync(ruta, token, GitProcessRunner.RunAsync);

        public static async Task<Resultado> InspeccionarAsync(string ruta, CancellationToken token,
            Func<string, CancellationToken, string[], Task<(int ExitCode, string Output, string Error)>> ejecutar)
        {
            token.ThrowIfCancellationRequested();
            var carpeta = ValidarCarpeta(ruta);
            var marca = Path.Combine(carpeta, ".git");
            Resultado Fallo(string detalle) => new(carpeta, Estado.NoVerificado, "", "", "", GitErrorDiagnostic.OcultarCredenciales(detalle));
            Task<(int ExitCode, string Output, string Error)> Git(params string[] args)
            {
                token.ThrowIfCancellationRequested();
                return ejecutar(carpeta, token, args);
            }
            var bare = await Git("rev-parse", "--is-bare-repository").ConfigureAwait(false);
            if (bare.ExitCode != 0)
            {
                if (!File.Exists(marca) && !Directory.Exists(marca) && bare.Error.Contains("not a git repository", StringComparison.OrdinalIgnoreCase))
                    return new(carpeta, Estado.SinGit, "", "", "", "Carpeta sin repositorio Git detectado.");
                return Fallo(bare.Error);
            }
            if (bare.Output.Trim() == "true") return new(carpeta, Estado.RepositorioBare, "", "", "", "Repositorio sin árbol de trabajo; selecciona un proyecto con archivos.");
            if (bare.Output.Trim() != "false") return Fallo("Git devolvió un estado inesperado.");
            var raiz = await Git("rev-parse", "--show-toplevel").ConfigureAwait(false);
            if (raiz.ExitCode != 0 || string.IsNullOrWhiteSpace(raiz.Output)) return Fallo(raiz.Error);
            var root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(raiz.Output.Trim()));
            var comparacion = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            if (!string.Equals(carpeta, root, comparacion))
                return new(carpeta, Estado.CarpetaInterior, root, "", "", "La carpeta pertenece a otro repositorio. Selecciona su raíz para conservar el historial.");
            var rama = await Git("symbolic-ref", "--quiet", "--short", "HEAD").ConfigureAwait(false);
            if (rama.ExitCode != 0 && rama.ExitCode != 1) return Fallo(rama.Error);
            var remotos = await Git("remote").ConfigureAwait(false);
            if (remotos.ExitCode != 0) return Fallo(remotos.Error);
            return new(carpeta, Estado.Repositorio, root, rama.ExitCode == 1 ? "HEAD separado" : rama.Output.Trim(),
                GitErrorDiagnostic.OcultarCredenciales(remotos.Output.Trim()), "Repositorio existente; no se ha modificado su historial.");
        }
    }
}
