using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    /// <summary>Ejecuta Git sin shell, con salida no bloqueante y cancelación del proceso completo.</summary>
    public static class GitProcessRunner
    {
        /// <summary>Prepara rutas literales sin enumerarlas en la línea de comandos de Windows.</summary>
        public static async Task<(int ExitCode, string Output, string Error)> AddSelectedAsync(
            string workingDirectory, CancellationToken cancellationToken, string[] paths)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(paths);
            if (paths.Length == 0) throw new ArgumentException("No hay archivos seleccionados.", nameof(paths));
            foreach (var path in paths)
                if (string.IsNullOrEmpty(path) || path.Contains('\0'))
                    throw new ArgumentException("Ruta Git inválida.", nameof(paths));

            string temp = Path.GetTempFileName();
            try
            {
                // NUL conserva espacios y saltos de línea; literal evita interpretar comodines.
                var content = new StringBuilder();
                foreach (var path in paths)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    content.Append(":(literal)").Append(path).Append('\0');
                }
                await File.WriteAllTextAsync(temp, content.ToString(), new UTF8Encoding(false, true),
                    cancellationToken).ConfigureAwait(false);
                return await RunAsync(workingDirectory, cancellationToken, "add", "-A",
                    "--pathspec-from-file=" + temp, "--pathspec-file-nul").ConfigureAwait(false);
            }
            finally
            {
                File.Delete(temp);
            }
        }

        public static async Task<(int ExitCode, string Output, string Error)> RunAsync(
            string workingDirectory, CancellationToken cancellationToken, params string[] arguments)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var auditOperation = GitAuditTrail.Clasificar(arguments);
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
            // Nunca interpolar argumentos en cmd.exe.
            psi.Environment["GIT_TERMINAL_PROMPT"] = "0";
            foreach (var argument in arguments)
                psi.ArgumentList.Add(argument);

            using var process = new Process { StartInfo = psi };
            try
            {
                process.Start();
            }
            catch
            {
                GitAuditTrail.RegistrarSeguro(workingDirectory, auditOperation, "error", categoria: "inicio de Git fallido");
                throw;
            }
            try
            {
                // Leer ambas tuberías desde el principio para evitar interbloqueos.
                var stdout = process.StandardOutput.ReadToEndAsync();
                var stderr = process.StandardError.ReadToEndAsync();
                await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
                var resultado = (process.ExitCode, await stdout.ConfigureAwait(false), await stderr.ConfigureAwait(false));
                GitAuditTrail.RegistrarSeguro(workingDirectory, auditOperation,
                    GitAuditTrail.ClasificarResultado(auditOperation, resultado.ExitCode, resultado.Item2),
                    resultado.ExitCode, resultado.ExitCode != 0 ? GitErrorDiagnostic.Clasificar(resultado.Item3 + "\n" + resultado.Item2) : null);
                return resultado;
            }
            catch (OperationCanceledException)
            {
                try { if (!process.HasExited) process.Kill(entireProcessTree: true); }
                catch (InvalidOperationException) { }
                // Esperar el final después de enviar la señal, antes de disponer el proceso.
                try { await process.WaitForExitAsync().ConfigureAwait(false); }
                catch (InvalidOperationException) { }
                GitAuditTrail.RegistrarSeguro(workingDirectory, auditOperation, "cancelado");
                throw;
            }
        }
    }
}
