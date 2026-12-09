#nullable enable annotations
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

        // Solo una rama local con commit, sin merge configurado y con origin disponible.
        // No sustituir un upstream existente aunque su referencia remota haya desaparecido.
        public static async Task<string?> RamaSinSeguimientoAsync(string carpeta, CancellationToken token)
        {
            var rama = await RunAsync(carpeta, token, "symbolic-ref", "--quiet", "HEAD").ConfigureAwait(false);
            string referencia = rama.Output.Trim();
            if (rama.ExitCode != 0 || !referencia.StartsWith("refs/heads/", StringComparison.Ordinal)) return null;
            string nombre = referencia.Substring("refs/heads/".Length);
            var commit = await RunAsync(carpeta, token, "rev-parse", "--verify", "HEAD").ConfigureAwait(false);
            if (commit.ExitCode != 0) return null;
            var merge = await RunAsync(carpeta, token, "config", "--get", "branch." + nombre + ".merge").ConfigureAwait(false);
            if (merge.ExitCode != 1) return null;
            var remoto = await RunAsync(carpeta, token, "config", "--get", "branch." + nombre + ".remote").ConfigureAwait(false);
            if (remoto.ExitCode != 1 && (remoto.ExitCode != 0 || remoto.Output.Trim() != "origin")) return null;
            var origin = await RunAsync(carpeta, token, "remote", "get-url", "--push", "origin").ConfigureAwait(false);
            return origin.ExitCode == 0 ? nombre : null;
        }

        public static string[] ArgumentosPublicarRama(string rama)
        {
            string referencia = "refs/heads/" + rama;
            return new[] { "push", "--no-force", "--no-follow-tags", "--recurse-submodules=no", "--set-upstream", "origin", referencia + ":" + referencia };
        }

        // Solo una rama con upstream remoto resoluble. No usar push implícito: puede
        // enviar otras ramas si push.default o remote.*.push están personalizados.
        public sealed record SubidaPendiente(string Rama, string Remoto, string Destino, string Sha, int Adelantados, int Atrasados)
        {
            public string[] Argumentos() => new[] { "push", "--no-force", "--no-follow-tags", "--recurse-submodules=no", "--", Remoto, Sha + ":" + Destino };
        }

        public static async Task<SubidaPendiente?> ConsultarSubidaPendienteAsync(string carpeta, CancellationToken token)
        {
            var rama = await RunAsync(carpeta, token, "symbolic-ref", "--quiet", "HEAD").ConfigureAwait(false);
            string referencia = rama.Output.Trim();
            if (rama.ExitCode != 0 || !referencia.StartsWith("refs/heads/", StringComparison.Ordinal)) return null;
            var seguimiento = await RunAsync(carpeta, token, "for-each-ref", "--format=%(refname)%09%(upstream:remotename)%09%(upstream:remoteref)", referencia).ConfigureAwait(false);
            if (seguimiento.ExitCode != 0) return null;
            string remoto = "", destino = "";
            foreach (string linea in seguimiento.Output.Split('\n'))
            {
                var campos = linea.TrimEnd('\r').Split('\t');
                if (campos.Length != 3 || campos[0] != referencia) continue;
                remoto = campos[1]; destino = campos[2]; break;
            }
            if (string.IsNullOrEmpty(remoto) || remoto == "." || !destino.StartsWith("refs/heads/", StringComparison.Ordinal)) return null;
            var url = await RunAsync(carpeta, token, "remote", "get-url", "--push", "--", remoto).ConfigureAwait(false);
            if (url.ExitCode != 0) return null;
            var sha = await RunAsync(carpeta, token, "rev-parse", "--verify", "HEAD").ConfigureAwait(false);
            if (sha.ExitCode != 0) return null;
            var divergencia = await RunAsync(carpeta, token, "rev-list", "--left-right", "--count", "HEAD...@{upstream}").ConfigureAwait(false);
            if (divergencia.ExitCode != 0 || !GitStatusParser.TryParseAheadBehind(divergencia.Output, out int ahead, out int behind)) return null;
            return new SubidaPendiente(referencia.Substring("refs/heads/".Length), remoto, destino, sha.Output.Trim(), ahead, behind);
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
