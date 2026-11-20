#nullable enable annotations
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmAOgodot
    {
        private CancellationTokenSource? estadoGitCts;
        private string? ultimaComprobacionRemota;
        private string? repositorioComprobado;

        // Se invoca tras cada operación y al cambiar de repositorio. Sin acceder a Internet.
        // Los controles visuales están definidos en FrmAOgodot.Designer.cs.
        private async void ActualizarEstadoGitEnBarra()
        {
            if (IsDisposed || Disposing || !IsHandleCreated || operacionGitCts != null) return;

            estadoGitCts?.Cancel();
            var cts = new CancellationTokenSource();
            estadoGitCts = cts;
            var token = cts.Token;
            var carpeta = repoPath;
            if (string.IsNullOrWhiteSpace(carpeta) || !Directory.Exists(carpeta))
            {
                toolStripStatusLabelRama.Text = "Rama: —";
                toolStripStatusLabelCambios.Text = "Cambios: —";
                toolStripStatusLabelFecha.Text = "Remoto: —";
                cts.Dispose();
                estadoGitCts = null;
                return;
            }

            try
            {
                var repo = await GitProcessRunner.RunAsync(carpeta, token, "rev-parse", "--is-inside-work-tree");
                if (repo.ExitCode != 0 || repo.Output.Trim() != "true")
                {
                    if (ReferenceEquals(estadoGitCts, cts))
                    {
                        toolStripStatusLabelRama.Text = "No es Git";
                        toolStripStatusLabelCambios.Text = "Cambios: —";
                        toolStripStatusLabelFecha.Text = "Remoto: —";
                    }
                    return;
                }

                var rama = await GitProcessRunner.RunAsync(carpeta, token, "branch", "--show-current");
                // Cache breve: evita repetir consultas consecutivas sin ocultar cambios duraderos.
                var cache = GitRepositoryCache.Shared;
                string salidaCambios;
                bool cambiosCorrectos;
                if (cache.TryGet(carpeta, "status", "porcelain-all", out salidaCambios))
                    cambiosCorrectos = true;
                else
                {
                    var consultaCambios = await GitProcessRunner.RunAsync(carpeta, token,
                        "status", "--porcelain", "--untracked-files=all");
                    salidaCambios = consultaCambios.Output;
                    cambiosCorrectos = consultaCambios.ExitCode == 0;
                    if (cambiosCorrectos && !token.IsCancellationRequested)
                        cache.Set(carpeta, "status", "porcelain-all", salidaCambios, TimeSpan.FromSeconds(2));
                }
                var remoto = await GitProcessRunner.RunAsync(carpeta, token, "remote", "get-url", "origin");
                string sincronizacion = "Sin remoto";
                if (remoto.ExitCode == 0)
                {
                    var upstream = await GitProcessRunner.RunAsync(carpeta, token, "rev-parse", "--abbrev-ref", "--symbolic-full-name", "@{upstream}");
                    if (upstream.ExitCode == 0)
                    {
                        var divergencia = await GitProcessRunner.RunAsync(carpeta, token,
                            "rev-list", "--left-right", "--count", "HEAD...@{upstream}");
                        sincronizacion = divergencia.ExitCode == 0 &&
                            GitStatusParser.TryParseAheadBehind(divergencia.Output, out int ahead, out int behind)
                            ? GitStatusParser.DescribirDivergencia(ahead, behind)
                            : "Sync: no disponible";
                    }
                    else sincronizacion = "Sin upstream";
                }

                token.ThrowIfCancellationRequested();
                if (!ReferenceEquals(estadoGitCts, cts) ||
                    !string.Equals(carpeta, repoPath, StringComparison.OrdinalIgnoreCase) || IsDisposed)
                    return;

                toolStripStatusLabelRama.Text = rama.ExitCode == 0 && !string.IsNullOrWhiteSpace(rama.Output)
                    ? "Rama: " + rama.Output.Trim() : "Rama: (HEAD separado)";
                toolStripStatusLabelRama.ToolTipText = toolStripStatusLabelRama.Text;
                toolStripStatusLabelCambios.Text = cambiosCorrectos
                    ? "Cambios: " + GitStatusParser.ContarArchivos(salidaCambios)
                    : "Cambios: ?";
                toolStripStatusLabelCambios.ToolTipText = "Archivos locales modificados, añadidos o sin seguimiento";
                string conexion = remoto.ExitCode != 0 ? "Sin origin" :
                    string.Equals(carpeta, repositorioComprobado, StringComparison.OrdinalIgnoreCase)
                        ? ultimaComprobacionRemota ?? "No verificada"
                        : "No verificada";
                toolStripStatusLabelFecha.Text = sincronizacion + " · " + conexion;
                toolStripStatusLabelFecha.ToolTipText = remoto.ExitCode == 0
                    ? "Origen configurado. Última comprobación remota: " + conexion
                    : "No hay un remoto origin configurado";
            }
            catch (OperationCanceledException) { /* Nueva consulta o nueva operación Git */ }
            catch (Exception)
            {
                if (ReferenceEquals(estadoGitCts, cts) && !IsDisposed)
                    toolStripStatusLabelFecha.Text = "Estado Git no disponible";
            }
            finally
            {
                if (ReferenceEquals(estadoGitCts, cts)) estadoGitCts = null;
                cts.Dispose();
            }
        }

        // Un remoto configurado no equivale a conexión. Solo registrar resultado de Git fetch/push/pull.
        private void RegistrarComprobacionRemota(bool correcto)
        {
            repositorioComprobado = repoPath;
            ultimaComprobacionRemota = (correcto ? "Remoto OK " : "Operación remota fallida ") + DateTime.Now.ToString("HH:mm");
        }
    }
}
