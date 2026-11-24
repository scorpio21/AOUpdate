#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    /// <summary>
    /// Linter PHP optativo. Ejecuta exclusivamente php -n -l sobre archivos locales;
    /// no invoca el código PHP ni pasa por un intérprete de comandos.
    /// </summary>
    public static class LinterPhpExterno
    {
        public sealed record Resultado(int ArchivosComprobados, IReadOnlyList<AnalizadorCodigoBasico.Hallazgo> Hallazgos, string Aviso);
        public const int MaximoArchivos = 100;
        private const int MaximoBytes = 1024 * 1024;
        private static readonly Regex LineaError = new(@"\bon line\s+(\d+)\b|\bline\s+(\d+)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        private static readonly HashSet<string> CarpetasOmitidas = new(StringComparer.OrdinalIgnoreCase)
        { ".git", ".vs", "bin", "obj", "node_modules", "vendor", "publish", "packages" };

        public static AnalizadorCodigoBasico.Hallazgo? InterpretarSalida(string archivo, string salida, int codigoSalida)
        {
            if (archivo is null) throw new ArgumentNullException(nameof(archivo));
            if (salida is null) throw new ArgumentNullException(nameof(salida));
            if (codigoSalida == 0) return null;
            var linea = 1;
            var coincidencia = LineaError.Match(salida);
            if (coincidencia.Success)
            {
                var numero = coincidencia.Groups[1].Success ? coincidencia.Groups[1].Value : coincidencia.Groups[2].Value;
                if (int.TryParse(numero, out var detectada) && detectada > 0) linea = detectada;
            }
            var mensaje = salida.Replace('\r', '\n').Split('\n')
                .Select(s => s.Trim())
                .FirstOrDefault(s => s.StartsWith("PHP Parse error:", StringComparison.OrdinalIgnoreCase)
                    || s.StartsWith("Parse error:", StringComparison.OrdinalIgnoreCase)
                    || s.StartsWith("PHP Fatal error:", StringComparison.OrdinalIgnoreCase)
                    || s.StartsWith("Fatal error:", StringComparison.OrdinalIgnoreCase));
            mensaje ??= "PHP informó un error de sintaxis.";
            if (mensaje.Length > 350) mensaje = mensaje[..350] + "…";
            return new(archivo, linea, "PHP_SINTAXIS", mensaje);
        }

        public static async Task<Resultado> AnalizarAsync(string directorio, CancellationToken cancelacion = default, int maxArchivos = MaximoArchivos, IProgress<int>? progreso = null)
        {
            if (maxArchivos < 0) throw new ArgumentOutOfRangeException(nameof(maxArchivos));
            cancelacion.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(directorio)) throw new ArgumentException("Indica una carpeta.", nameof(directorio));
            var raiz = Path.GetFullPath(directorio);
            if (!Directory.Exists(raiz)) throw new DirectoryNotFoundException(raiz);
            var encontrados = new List<AnalizadorCodigoBasico.Hallazgo>();
            int analizados = 0;
            string? aviso = null;
            foreach (var ruta in EnumerarPhp(raiz, cancelacion))
            {
                cancelacion.ThrowIfCancellationRequested();
                if (maxArchivos != 0 && analizados >= maxArchivos) { aviso = $"Límite de {maxArchivos} archivos PHP alcanzado."; break; }
                try
                {
                    using var proceso = new Process();
                    proceso.StartInfo = new ProcessStartInfo("php")
                    {
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        WorkingDirectory = raiz
                    };
                    proceso.StartInfo.ArgumentList.Add("-n");
                    proceso.StartInfo.ArgumentList.Add("-l");
                    proceso.StartInfo.ArgumentList.Add(ruta);
                    if (!proceso.Start()) { aviso = "No se pudo iniciar PHP."; break; }
                    analizados++;
                    progreso?.Report(analizados);
                    using var limite = CancellationTokenSource.CreateLinkedTokenSource(cancelacion);
                    limite.CancelAfter(TimeSpan.FromSeconds(10));
                    try
                    {
                        // Leer ambos flujos simultáneamente para evitar interbloqueos.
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
                        aviso = "Se agotó el tiempo de espera de PHP (10 segundos por archivo).";
                        break;
                    }
                    catch (OperationCanceledException)
                    {
                        if (!proceso.HasExited) proceso.Kill(entireProcessTree: true);
                        throw;
                    }
                }
                catch (System.ComponentModel.Win32Exception)
                {
                    aviso = "No se encontró php.exe en PATH; se mantiene el análisis interno.";
                    break;
                }
                catch (IOException ex)
                {
                    aviso = "No se pudo ejecutar PHP: " + ex.Message;
                    break;
                }
            }
            cancelacion.ThrowIfCancellationRequested();
            return new(analizados, encontrados, aviso ?? string.Empty);
        }

        private static IEnumerable<string> EnumerarPhp(string raiz, CancellationToken cancelacion)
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
                    catch (IOException) { /* Carpeta desaparecida. */ }
                    catch (UnauthorizedAccessException) { /* Carpeta protegida. */ }
                }
                foreach (var ruta in archivos)
                {
                    cancelacion.ThrowIfCancellationRequested();
                    if (!string.Equals(Path.GetExtension(ruta), ".php", StringComparison.OrdinalIgnoreCase)) continue;
                    FileInfo info;
                    try { info = new FileInfo(ruta); if ((info.Attributes & FileAttributes.ReparsePoint) != 0 || info.Length > MaximoBytes) continue; }
                    catch (IOException) { continue; }
                    catch (UnauthorizedAccessException) { continue; }
                    yield return ruta;
                }
            }
        }
    }
}
