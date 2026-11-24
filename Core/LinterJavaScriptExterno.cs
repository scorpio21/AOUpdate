#nullable enable
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    /// <summary>Valida sintaxis JavaScript sin ejecutar scripts mediante node --check.</summary>
    public static class LinterJavaScriptExterno
    {
        public sealed record Resultado(int ArchivosComprobados, IReadOnlyList<AnalizadorCodigoBasico.Hallazgo> Hallazgos, string Aviso);
        public const int MaximoArchivos = 100;
        private const int MaximoBytes = 1024 * 1024;
        private static readonly HashSet<string> CarpetasOmitidas = new(StringComparer.OrdinalIgnoreCase)
        { ".git", ".vs", "bin", "obj", "node_modules", "vendor", "publish", "packages", "dist", "build" };
        private static readonly HashSet<string> Extensiones = new(StringComparer.OrdinalIgnoreCase)
        { ".js", ".mjs", ".cjs" };
        private static readonly Regex LineaError = new(@"(?m)^.*?:(\d+)\s*$", RegexOptions.CultureInvariant);

        public static AnalizadorCodigoBasico.Hallazgo? InterpretarSalida(string archivo, string salida, int codigoSalida)
        {
            ArgumentNullException.ThrowIfNull(archivo);
            ArgumentNullException.ThrowIfNull(salida);
            if (codigoSalida == 0) return null;
            int linea = 1;
            var match = LineaError.Match(salida);
            if (match.Success && int.TryParse(match.Groups[1].Value, out var numero) && numero > 0)
                linea = numero;
            var mensaje = salida.Replace('\r', '\n').Split('\n')
                .Select(s => s.Trim())
                .FirstOrDefault(s => s.Contains("SyntaxError:", StringComparison.OrdinalIgnoreCase));
            mensaje ??= "Node.js informó un error de sintaxis.";
            if (mensaje.Length > 350) mensaje = mensaje[..350] + "…";
            return new(archivo, linea, "JS_SINTAXIS", mensaje);
        }

        public static async Task<Resultado> AnalizarAsync(string directorio, CancellationToken cancelacion = default, int maxArchivos = MaximoArchivos, IProgress<int>? progreso = null)
        {
            if (maxArchivos < 0) throw new ArgumentOutOfRangeException(nameof(maxArchivos));
            cancelacion.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(directorio)) throw new ArgumentException("Indica una carpeta.", nameof(directorio));
            var raiz = Path.GetFullPath(directorio);
            if (!Directory.Exists(raiz)) throw new DirectoryNotFoundException(raiz);
            int analizados = 0;
            string aviso = string.Empty;
            var encontrados = new List<AnalizadorCodigoBasico.Hallazgo>();
            foreach (var ruta in EnumerarArchivos(raiz, cancelacion))
            {
                cancelacion.ThrowIfCancellationRequested();
                if (maxArchivos != 0 && analizados >= maxArchivos) { aviso = $"Límite de {maxArchivos} archivos JavaScript alcanzado."; break; }
                try
                {
                    using var proceso = new Process();
                    proceso.StartInfo = new ProcessStartInfo("node")
                    {
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        WorkingDirectory = raiz
                    };
                    proceso.StartInfo.ArgumentList.Add("--check");
                    proceso.StartInfo.ArgumentList.Add(ruta);
                    if (!proceso.Start()) { aviso = "No se pudo iniciar Node.js."; break; }
                    analizados++;
                    progreso?.Report(analizados);
                    using var limite = CancellationTokenSource.CreateLinkedTokenSource(cancelacion);
                    limite.CancelAfter(TimeSpan.FromSeconds(10));
                    try
                    {
                        var stdout = proceso.StandardOutput.ReadToEndAsync(limite.Token);
                        var stderr = proceso.StandardError.ReadToEndAsync(limite.Token);
                        await proceso.WaitForExitAsync(limite.Token).ConfigureAwait(false);
                        var salida = (await stderr.ConfigureAwait(false)) + "\n" + (await stdout.ConfigureAwait(false));
                        var hallazgo = InterpretarSalida(Path.GetRelativePath(raiz, ruta), salida, proceso.ExitCode);
                        if (hallazgo is not null) encontrados.Add(hallazgo);
                    }
                    catch (OperationCanceledException) when (!cancelacion.IsCancellationRequested)
                    {
                        if (!proceso.HasExited) proceso.Kill(entireProcessTree: true);
                        aviso = "Se agotó el tiempo de espera de Node.js (10 segundos por archivo).";
                        break;
                    }
                    catch (OperationCanceledException)
                    {
                        if (!proceso.HasExited) proceso.Kill(entireProcessTree: true);
                        throw;
                    }
                }
                catch (Win32Exception)
                {
                    aviso = "No se encontró node.exe en PATH; se mantiene el análisis interno.";
                    break;
                }
                catch (IOException ex)
                {
                    aviso = "No se pudo ejecutar Node.js: " + ex.Message;
                    break;
                }
            }
            cancelacion.ThrowIfCancellationRequested();
            return new(analizados, encontrados, aviso);
        }

        private static IEnumerable<string> EnumerarArchivos(string raiz, CancellationToken cancelacion)
        {
            var pendientes = new Stack<string>();
            pendientes.Push(raiz);
            while (pendientes.Count > 0)
            {
                cancelacion.ThrowIfCancellationRequested();
                var carpeta = pendientes.Pop();
                string[] subdirectorios;
                string[] archivos;
                try { subdirectorios = Directory.GetDirectories(carpeta); archivos = Directory.GetFiles(carpeta); }
                catch (IOException) { continue; }
                catch (UnauthorizedAccessException) { continue; }
                Array.Sort(subdirectorios, StringComparer.OrdinalIgnoreCase);
                Array.Sort(archivos, StringComparer.OrdinalIgnoreCase);
                foreach (var subdirectorio in subdirectorios.Reverse())
                {
                    if (CarpetasOmitidas.Contains(Path.GetFileName(subdirectorio))) continue;
                    try { if ((File.GetAttributes(subdirectorio) & FileAttributes.ReparsePoint) == 0) pendientes.Push(subdirectorio); }
                    catch (IOException) { }
                    catch (UnauthorizedAccessException) { }
                }
                foreach (var ruta in archivos)
                {
                    cancelacion.ThrowIfCancellationRequested();
                    if (!Extensiones.Contains(Path.GetExtension(ruta))) continue;
                    try
                    {
                        var info = new FileInfo(ruta);
                        if ((info.Attributes & FileAttributes.ReparsePoint) != 0 || info.Length > MaximoBytes) continue;
                    }
                    catch (IOException) { continue; }
                    catch (UnauthorizedAccessException) { continue; }
                    yield return ruta;
                }
            }
        }
    }
}
