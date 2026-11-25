using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    public static class PrimerCommitProyecto
    {
        public sealed record Archivo(string Ruta, long Bytes, string Aviso, bool Permitido);
        public static bool RutaSensible(string ruta)
        {
            var partes = ruta.Replace('\\', '/').Split('/');
            var nombre = partes.Last().ToLowerInvariant();
            return partes.Any(p => new[] { ".git", ".vs", "bin", "obj", "node_modules", ".godot" }.Contains(p.ToLowerInvariant())) ||
                nombre == ".env" || nombre.StartsWith(".env.", StringComparison.Ordinal) ||
                new[] { ".pem", ".key", ".pfx", ".p12", ".bak", ".user", ".suo" }.Any(e => nombre.EndsWith(e, StringComparison.Ordinal)) ||
                new[] { "id_rsa", "id_ed25519", "credentials.json", "secrets.json", "export_credentials.cfg" }.Contains(nombre);
        }
        public static bool PosibleSecreto(string texto) => Regex.IsMatch(texto,
            @"-----BEGIN [A-Z ]*PRIVATE KEY-----|gh[pousr]_[A-Za-z0-9]{20,}|github_pat_[A-Za-z0-9_]{20,}|AKIA[A-Z0-9]{16}|(?im)(?:password|api[_-]?key|secret|token)\s*[""']?\s*[:=]\s*[""'][^""'\r\n]{8,}[""']",
            RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
        private static string RutaSegura(string raiz, string relativa)
        {
            if (string.IsNullOrWhiteSpace(relativa) || Path.IsPathRooted(relativa) || relativa.Contains('\\') || relativa.Split('/').Any(p => p == ".." || p == "." || p.Length == 0))
                throw new InvalidOperationException("Ruta de archivo no válida.");
            var actual = raiz;
            foreach (var parte in relativa.Split('/'))
            {
                actual = Path.Combine(actual, parte);
                if ((File.GetAttributes(actual) & FileAttributes.ReparsePoint) != 0) throw new InvalidOperationException("Enlace o punto de reanálisis no admitido.");
            }
            if (!File.Exists(actual)) throw new InvalidOperationException("El elemento no es un archivo regular.");
            return actual;
        }
        private static async Task<string> Git(string raiz, CancellationToken token, params string[] args)
        {
            var r = await GitProcessRunner.RunAsync(raiz, token, args).ConfigureAwait(false);
            if (r.ExitCode != 0) throw new InvalidOperationException(GitErrorDiagnostic.OcultarCredenciales(r.Error + "\n" + r.Output));
            return r.Output;
        }
        private static async Task Verificar(string raiz, CancellationToken token, bool indiceVacio)
        {
            var estado = await ProyectoLocalGit.InspeccionarAsync(raiz, token).ConfigureAwait(false);
            if (estado.Tipo != ProyectoLocalGit.Estado.Repositorio || estado.Rama == "HEAD separado") throw new InvalidOperationException("Selecciona la raíz de un repositorio con rama activa.");
            var head = await GitProcessRunner.RunAsync(raiz, token, "rev-parse", "--verify", "--quiet", "HEAD").ConfigureAwait(false);
            if (head.ExitCode != 1) throw new InvalidOperationException("Esta fase solo permite el primer commit de un repositorio sin historial.");
            if (indiceVacio && (await Git(raiz, token, "ls-files", "--cached", "-z").ConfigureAwait(false)).Length != 0)
                throw new InvalidOperationException("El índice contiene archivos preparados. Revísalos antes de continuar.");
        }
        public static async Task<IReadOnlyList<Archivo>> ListarAsync(string ruta, CancellationToken token)
        {
            var raiz = ProyectoLocalGit.ValidarCarpeta(ruta);
            await Verificar(raiz, token, true).ConfigureAwait(false);
            var salida = await Git(raiz, token, "ls-files", "--others", "--exclude-standard", "-z").ConfigureAwait(false);
            var rutas = salida.Split('\0', StringSplitOptions.RemoveEmptyEntries);
            if (rutas.Length > 10000) throw new InvalidOperationException("Más de 10000 archivos: ajusta .gitignore antes de continuar.");
            var lista = new List<Archivo>();
            foreach (var relativa in rutas)
            {
                token.ThrowIfCancellationRequested();
                try
                {
                    var archivo = RutaSegura(raiz, relativa);
                    var bytes = new FileInfo(archivo).Length;
                    var aviso = RutaSensible(relativa) ? "Ruta sensible o generada" : bytes > 50L * 1024 * 1024 ? "Supera 50 MiB" : "";
                    if (aviso.Length == 0 && bytes <= 1024 * 1024 && PosibleSecreto(await File.ReadAllTextAsync(archivo, token).ConfigureAwait(false))) aviso = "Posible secreto";
                    lista.Add(new Archivo(relativa, bytes, aviso.Length != 0 ? aviso : bytes > 1024 * 1024 ? "Contenido no inspeccionado (>1 MiB)" : "", aviso.Length == 0));
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is InvalidOperationException || ex is RegexMatchTimeoutException || ex is ArgumentException)
                { lista.Add(new Archivo(relativa, 0, "Archivo no verificable", false)); }
            }
            return lista;
        }
        public static async Task CommitAsync(string ruta, IEnumerable<string> seleccion, string mensaje, CancellationToken token)
        {
            var raiz = ProyectoLocalGit.ValidarCarpeta(ruta);
            var elegidos = seleccion.Distinct(StringComparer.Ordinal).ToArray();
            if (elegidos.Length == 0 || string.IsNullOrWhiteSpace(mensaje)) throw new ArgumentException("Selecciona archivos e introduce un mensaje.");
            var lista = await ListarAsync(raiz, token).ConfigureAwait(false);
            var permitidos = lista.Where(a => a.Permitido).Select(a => a.Ruta).ToHashSet(StringComparer.Ordinal);
            if (elegidos.Any(a => !permitidos.Contains(a))) throw new InvalidOperationException("La selección ha cambiado o contiene archivos bloqueados.");
            // Argumentos literales, lotes pequeños para el límite de línea de comandos de Windows.
            foreach (var rutaArchivo in elegidos)
                await Git(raiz, token, "--literal-pathspecs", "add", "--", rutaArchivo).ConfigureAwait(false);
            await Verificar(raiz, token, false).ConfigureAwait(false);
            var indice = (await Git(raiz, token, "ls-files", "--cached", "-z").ConfigureAwait(false)).Split('\0', StringSplitOptions.RemoveEmptyEntries);
            if (!elegidos.ToHashSet(StringComparer.Ordinal).SetEquals(indice)) throw new InvalidOperationException("El índice no coincide con la selección. No se realizará commit.");
            await Git(raiz, token, "commit", "-m", mensaje).ConfigureAwait(false);
        }
    }
}
