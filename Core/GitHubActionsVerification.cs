#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Run = AOUpdate.Core.GitHubActionsReader.Ejecucion;
namespace AOUpdate.Core;

public static class GitHubActionsVerification
{
    public sealed record Resultado(int Confirmadas, int Pendientes, bool InventarioVerificado, int Consultas);
    // Solo lectura: nunca reenvía DELETE ni amplía los objetivos autorizados.
    public static async Task<Resultado> VerificarAsync(IEnumerable<long> aceptadas,
        Func<CancellationToken, Task<IReadOnlyList<Run>>> inventario, CancellationToken ct,
        int intentos = 5, TimeSpan? pausa = null)
    {
        if (intentos < 1) throw new ArgumentOutOfRangeException(nameof(intentos));
        var ids = aceptadas.ToHashSet();
        if (ids.Count == 0) return new(0, 0, true, 0);
        int consultas = 0;
        int pendientes = ids.Count;
        bool valido = false;
        for (int i = 0; i < intentos; i++)
        {
            if (i > 0) await Task.Delay(pausa ?? TimeSpan.FromSeconds(2), ct).ConfigureAwait(false);
            ct.ThrowIfCancellationRequested();
            consultas++;
            try
            {
                var actuales = await inventario(ct).ConfigureAwait(false);
                var presentes = actuales.Select(r => r.Id).ToHashSet();
                if (presentes.Count != actuales.Count || presentes.Any(id => id <= 0))
                {
                    valido = false;
                    continue;
                }
                pendientes = ids.Count(presentes.Contains);
                valido = true;
                if (pendientes == 0) break;
            }
            catch (OperationCanceledException) { throw; }
            // GitHub puede devolver temporalmente un total distinto al listado tras DELETE.
            // Reintentar exclusivamente la lectura, nunca el borrado.
            catch (InvalidOperationException) { valido = false; }
        }
        return new(valido ? ids.Count - pendientes : 0, valido ? pendientes : ids.Count, valido, consultas);
    }
}
