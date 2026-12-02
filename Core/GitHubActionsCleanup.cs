#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Op = AOUpdate.Core.GitHubMaintenancePolicy.Operacion;
using Run = AOUpdate.Core.GitHubActionsReader.Ejecucion;

namespace AOUpdate.Core;

public sealed class GitHubActionsCleanup(HttpClient cliente, GitHubMaintenanceGuard guard)
{
    public sealed record Item(long Id, string Estado, bool AuditoriaCompleta);
    public sealed record Progreso(int Total, int Procesadas, long Id, Item? Resultado);
    // El lote se confirma completo antes de llamar al servicio. Se interrumpe al primer fallo.
    public async Task<IReadOnlyList<Item>> EjecutarAsync(string repo, string token, Op op,
        IReadOnlyList<Run> seleccion, int dias, Func<GitHubMaintenanceGuard.VistaPrevia,bool> confirmar,
        CancellationToken ct = default, Func<Run,CancellationToken,Task<bool>>? verificarRetencion = null,
        Action<Progreso>? progreso = null, Func<bool>? detenerEntreOperaciones = null)
    {
        if (op is not (Op.BorrarEjecucion or Op.BorrarLogs)) throw new ArgumentException("Operación no válida.");
        repo = GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(repo);
        token = GitHubMaintenanceCredentialStore.Validar(token);
        var plan = GitHubActionsCleanupPreview.Preparar(seleccion, dias, DateTimeOffset.UtcNow);
        var resultados = new List<Item>();
        foreach (var run in plan)
        {
            if (ct.IsCancellationRequested || detenerEntreOperaciones?.Invoke() == true) break;
            progreso?.Invoke(new(plan.Count, resultados.Count, run.Id, null));
            string id = run.Id.ToString(CultureInfo.InvariantCulture);
            string ruta = $"https://api.github.com/repos/{repo}/actions/runs/{id}";
            try
            {
                using var consulta = Peticion(HttpMethod.Get, ruta, token);
                using var respuesta = await cliente.SendAsync(consulta, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
                if (!respuesta.IsSuccessStatusCode)
                { resultados.Add(new(run.Id, GitHubMaintenancePolicy.Diagnosticar(respuesta.StatusCode), true)); break; }
                using var doc = await JsonDocument.ParseAsync(await respuesta.Content.ReadAsStreamAsync(ct).ConfigureAwait(false), cancellationToken: ct).ConfigureAwait(false);
                var e = doc.RootElement;
                if (!e.TryGetProperty("id", out var i) || !i.TryGetInt64(out long actualId) || actualId != run.Id ||
                    !e.TryGetProperty("status", out var s) || s.ValueKind != JsonValueKind.String ||
                    !e.TryGetProperty("created_at", out var f) || f.ValueKind != JsonValueKind.String ||
                    !DateTimeOffset.TryParse(f.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var fecha) ||
                    !GitHubActionsCleanupPreview.Elegible(run with { Estado = s.GetString() ?? "", Creada = fecha }, dias, DateTimeOffset.UtcNow))
                { resultados.Add(new(run.Id, "Excluida: estado o fecha ya no elegibles.", true)); continue; }
                var actual = run with { Estado = s.GetString() ?? "", Creada = fecha };
                if (verificarRetencion != null && !await verificarRetencion(actual, ct).ConfigureAwait(false))
                { resultados.Add(new(run.Id, "Retención no verificable: lote detenido sin borrar esta ejecución.", true)); break; }
                var resultado = await guard.EjecutarAsync(repo, op, id, confirmar, async (_, cancelacion) =>
                {
                    using var solicitud = Peticion(HttpMethod.Delete, ruta + (op == Op.BorrarLogs ? "/logs" : ""), token);
                    using var r = await cliente.SendAsync(solicitud, HttpCompletionOption.ResponseHeadersRead, cancelacion).ConfigureAwait(false);
                    return r.StatusCode;
                }, ct).ConfigureAwait(false);
                string estado = resultado.EstadoOperacion.ToString();
                if (resultado.Http is int http && resultado.EstadoOperacion != GitHubMaintenanceGuard.Estado.Aceptada)
                    estado += ": " + GitHubMaintenancePolicy.Diagnosticar((HttpStatusCode)http);
                resultados.Add(new(run.Id, estado, resultado.AuditoriaCompleta));
                if (!resultado.AuditoriaCompleta || resultado.EstadoOperacion != GitHubMaintenanceGuard.Estado.Aceptada) break;
            }
            catch (OperationCanceledException) { resultados.Add(new(run.Id, "Consulta previa cancelada o agotada; no se envió el borrado.", true)); break; }
            catch (Exception) { resultados.Add(new(run.Id, "No se pudo verificar la ejecución; no se envió el borrado.", true)); break; }
            finally
            {
                if (resultados.Count > 0 && resultados[^1].Id == run.Id)
                    progreso?.Invoke(new(plan.Count, resultados.Count, run.Id, resultados[^1]));
            }
        }
        return resultados.AsReadOnly();
    }
    private static HttpRequestMessage Peticion(HttpMethod metodo, string ruta, string token)
    {
        var req = new HttpRequestMessage(metodo, ruta);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        req.Headers.UserAgent.ParseAdd("AOUpdate/1.0.10");
        req.Headers.Accept.ParseAdd("application/vnd.github+json");
        return req;
    }
}
