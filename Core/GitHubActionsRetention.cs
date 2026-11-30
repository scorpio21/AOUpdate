#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Run = AOUpdate.Core.GitHubActionsReader.Ejecucion;
namespace AOUpdate.Core;
public static class GitHubActionsRetention
{
    public static IReadOnlyList<Run> Plan(IEnumerable<Run> ejecuciones, int conservar, int dias, DateTimeOffset ahora)
    {
        if (conservar < 5) throw new ArgumentOutOfRangeException(nameof(conservar));
        var todas = ejecuciones.ToArray();
        if (todas.Any(r => r.Id <= 0 || !r.Creada.HasValue || r.Creada.Value > ahora) || todas.Select(r => r.Id).Distinct().Count() != todas.Length)
            throw new InvalidOperationException("Inventario de ejecuciones incompleto o incoherente. No se permite borrar.");
        return todas.OrderByDescending(r => r.Creada).ThenByDescending(r => r.Id).Skip(conservar)
            .Where(r => GitHubActionsCleanupPreview.Elegible(r, dias, ahora)).ToArray();
    }
    public static async Task<IReadOnlyList<Run>> InventarioAsync(GitHubActionsReader api, string repo, string token, CancellationToken ct)
    {
        var runs = new List<Run>();
        int? total = null;
        for (int p = 1; ; p++)
        {
            var datos = await api.EjecucionesAsync(repo, token, p, ct: ct).ConfigureAwait(false);
            total ??= datos.Total;
            if (total != datos.Total || (datos.HaySiguiente && datos.Elementos.Count == 0)) throw new InvalidOperationException("El inventario cambió durante la consulta. Vuelve a consultar.");
            runs.AddRange(datos.Elementos);
            if (!datos.HaySiguiente) break;
        }
        if (runs.Count != total || runs.Select(r => r.Id).Distinct().Count() != runs.Count)
            throw new InvalidOperationException("No se pudo verificar el inventario completo. No se permite borrar.");
        return runs;
    }
    // Basta demostrar que existen N ejecuciones distintas más recientes que la candidata.
    // La API no ofrece una operación atómica que combine esta comprobación y el DELETE.
    public static async Task<bool> VerificarNuevasAsync(GitHubActionsReader api, string repo, string token, Run candidata, int conservar, CancellationToken ct)
    {
        if (conservar < 5 || candidata.Id <= 0 || !candidata.Creada.HasValue) return false;
        var ids = new HashSet<long>();
        int nuevas = 0;
        int? total = null;
        for (int p = 1; ; p++)
        {
            var datos = await api.EjecucionesAsync(repo, token, p, ct: ct).ConfigureAwait(false);
            total ??= datos.Total;
            if (total != datos.Total || total <= conservar || datos.Elementos.Count == 0) return false;
            foreach (var r in datos.Elementos)
            {
                if (r.Id <= 0 || !r.Creada.HasValue || !ids.Add(r.Id)) return false;
                if (r.Id != candidata.Id && (r.Creada.Value > candidata.Creada.Value ||
                    (r.Creada.Value == candidata.Creada.Value && r.Id > candidata.Id))) nuevas++;
            }
            if (ids.Count > total) return false;
            if (nuevas >= conservar) return true;
            if (!datos.HaySiguiente) return false;
        }
    }
}
