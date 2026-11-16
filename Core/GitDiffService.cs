using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    public sealed record GitChangedFile(string Path, string Status, bool IsUntracked);

    public static class GitDiffService
    {
        // -z evita errores con rutas que contienen espacios, comillas o saltos de línea.
        public static IReadOnlyList<GitChangedFile> ParseStatus(string output)
        {
            var files = new List<GitChangedFile>();
            if (string.IsNullOrEmpty(output)) return files;
            var entries = output.Split('\0');
            for (int i = 0; i < entries.Length; i++)
            {
                var entry = entries[i];
                if (entry.Length < 4 || entry[2] != ' ') continue;
                var status = entry[..2];
                var path = entry[3..];
                // En porcelain v1 -z: primero el nombre nuevo y después el anterior.
                if ((status.Contains('R') || status.Contains('C')) && i + 1 < entries.Length)
                    i++;
                files.Add(new GitChangedFile(path, status, status == "??"));
            }
            return files;
        }

        private static async Task<(int Code, string Output, string Error)> RunAsync(string repo, params string[] args)
        {
            using var process = new Process();
            process.StartInfo = new ProcessStartInfo("git")
            {
                WorkingDirectory = repo,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            foreach (var arg in args) process.StartInfo.ArgumentList.Add(arg);
            process.Start();
            var stdout = process.StandardOutput.ReadToEndAsync();
            var stderr = process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync();
            return (process.ExitCode, await stdout, await stderr);
        }

        public static async Task<IReadOnlyList<GitChangedFile>> GetChangedFilesAsync(string repo)
        {
            var result = await RunAsync(repo, "-c", "core.quotepath=false", "status", "--porcelain=v1", "-z", "--untracked-files=all");
            if (result.Code != 0) throw new InvalidOperationException(result.Error);
            return ParseStatus(result.Output);
        }

        public static async Task<string> GetDiffAsync(string repo, GitChangedFile file)
        {
            if (!file.IsUntracked)
            {
                var result = await RunAsync(repo, "-c", "core.quotepath=false", "diff", "--no-ext-diff", "--no-textconv", "HEAD", "--", file.Path);
                if (result.Code == 0) return string.IsNullOrWhiteSpace(result.Output)
                    ? "Sin diferencias de texto (puede tratarse de un archivo binario o un cambio de metadatos)."
                    : result.Output;
                // Repositorio sin commit inicial: mostrar diff sin HEAD.
                var fallback = await RunAsync(repo, "diff", "--no-ext-diff", "--no-textconv", "--", file.Path);
                if (fallback.Code != 0) throw new InvalidOperationException(result.Error);
                return fallback.Output;
            }
            // Untracked: evitar leer fuera del repositorio por rutas malformadas.
            var absolute = Path.GetFullPath(Path.Combine(repo, file.Path));
            var root = Path.GetFullPath(repo).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            if (!absolute.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Ruta fuera del repositorio.");
            if (!File.Exists(absolute)) return "El archivo ya no existe. Actualiza la lista.";
            var info = new FileInfo(absolute);
            if (info.Length > 1024 * 1024) return "Archivo nuevo de más de 1 MB. No se muestra su contenido.";
            var bytes = await File.ReadAllBytesAsync(absolute);
            if (bytes.Contains((byte)0)) return "Archivo binario nuevo. No se muestra su contenido.";
            var content = Encoding.UTF8.GetString(bytes);
            return "--- /dev/null\n+++ b/" + file.Path + "\n@@ -0,0 +1 @@\n" +
                string.Join("\n", content.Replace("\r\n", "\n").Split('\n').Select(line => "+" + line));
        }
    }
}
