#nullable enable annotations
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace AOUpdate.Core
{
    /// <summary>Issue #26, fase 1: registro local de operaciones Git; nunca almacena argumentos ni salidas; registra códigos y categorías cerradas.</summary>
    public static class GitAuditTrail
    {
        private static readonly object Sync = new();
        public static string DefaultFile => Path.Combine(Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData), "AOUpdate", "auditoria-git.jsonl");

        public sealed record Entry(DateTimeOffset FechaUtc, string Repositorio, string Operacion, string Resultado, string Usuario = "", int? CodigoSalida = null, string? Categoria = null);

        // Lista cerrada: los argumentos pueden contener tokens, URL con credenciales o textos privados.
        public static string? Clasificar(string[]? arguments)
        {
            if (arguments == null || arguments.Length == 0) return null;
            var verb = arguments[0].ToLowerInvariant();
            switch (verb)
            {
                case "fetch": return "fetch";
                case "pull": return "pull";
                case "push": return "push";
                case "commit": return "commit";
                case "checkout": return "checkout";
                case "switch": return "switch";
                case "merge": return "merge";
                case "rebase": return "rebase";
                case "reset": return "reset";
                case "clean": return "clean";
                case "cherry-pick": return "cherry-pick";
                case "revert": return "revert";
                case "add": return "add";
                case "rm": return "rm";
                case "mv": return "mv";
                case "init": return "init";
                case "stash":
                    return arguments.Length > 1 && new[] { "list", "show" }.Contains(arguments[1], StringComparer.OrdinalIgnoreCase) ? null : "stash";
                case "branch":
                    // --list, --show-current y --contains son consultas; evita auditar operaciones de lectura.
                    return arguments.Length > 1 && (arguments[1].StartsWith("-", StringComparison.Ordinal) || arguments[1] == "--show-current")
                        && arguments[1] != "-M" && arguments[1] != "-m" && arguments[1] != "-d" && arguments[1] != "-D"
                        ? null : "branch";
                case "tag":
                    return arguments.Length <= 1 || (arguments[1].StartsWith("-", StringComparison.Ordinal)
                        && arguments[1] != "-a" && arguments[1] != "-d" && arguments[1] != "-f") ? null : "tag";
                default: return null;
            }
        }

        public static void Registrar(string ruta, Entry entry)
        {
            if (string.IsNullOrWhiteSpace(ruta)) throw new ArgumentException("Falta ruta de auditoría.");
            if (entry.Operacion.Length > 50 || entry.Resultado.Length > 30) throw new ArgumentException("Valor demasiado largo.");
            string carpeta = Path.GetDirectoryName(Path.GetFullPath(ruta))!;
            lock (Sync)
            {
                Directory.CreateDirectory(carpeta);
                File.AppendAllText(ruta, JsonSerializer.Serialize(entry) + "\n", Encoding.UTF8);
            }
        }

        // "Sin cambios" solo cuando Git lo confirma expresamente. Un fetch exitoso
        // no implica necesariamente que hayan cambiado las referencias remotas.
        public static string ClasificarResultado(string? operacion, int exitCode, string? salida)
        {
            if (exitCode != 0) return "error";
            if (string.Equals(operacion, "pull", StringComparison.OrdinalIgnoreCase))
            {
                var texto = (salida ?? "").Trim();
                if (string.Equals(texto, "Already up to date.", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(texto, "Already up-to-date.", StringComparison.OrdinalIgnoreCase))
                    return "sin cambios";
            }
            return "correcto";
        }

        // La auditoría es auxiliar: un disco sin espacio no debe impedir la operación Git.
        public static void RegistrarSeguro(string repo, string? operacion, string resultado, int? codigoSalida = null, string? categoria = null)
        {
            if (operacion == null) return;
            try
            {
                Registrar(DefaultFile, new Entry(
                    DateTimeOffset.UtcNow,
                    repo,
                    operacion,
                    resultado,
                    Environment.UserName, codigoSalida, categoria));
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            catch (ArgumentException) { }
        }

        public static IReadOnlyList<Entry> Leer(string ruta, int maximo = 1000)
        {
            if (maximo < 1 || maximo > 10000) throw new ArgumentOutOfRangeException(nameof(maximo));
            if (!File.Exists(ruta)) return Array.Empty<Entry>();
            // Límite por línea para tolerar registros dañados y no cargar contenido ilimitado.
            return File.ReadLines(ruta).TakeLast(maximo).Where(l => l.Length <= 8192).Select(l =>
            {
                try { return JsonSerializer.Deserialize<Entry>(l); }
                catch (JsonException) { return null; }
            }).Where(e => e != null).Select(e => e!).ToArray();
        }
    }
}
