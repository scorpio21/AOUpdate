#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Run = AOUpdate.Core.GitHubActionsReader.Ejecucion;
namespace AOUpdate.Core;

public static class GitHubActionsCleanupPreview
{
    public static bool CumpleAntiguedad(Run run, int dias, DateTimeOffset ahora)
    {
        if (dias < 0) throw new ArgumentOutOfRangeException(nameof(dias));
        return dias == 0 || (run.Creada is DateTimeOffset fecha && fecha <= ahora.AddDays(-dias));
    }

    public static bool Elegible(Run run, int dias, DateTimeOffset ahora) =>
        run.Id > 0 && string.Equals(run.Estado, "completed", StringComparison.OrdinalIgnoreCase) &&
        run.Creada is DateTimeOffset fecha && fecha <= ahora && CumpleAntiguedad(run, dias, ahora);

    public static IReadOnlyList<Run> Preparar(IEnumerable<Run> seleccion, int dias, DateTimeOffset ahora) =>
        seleccion.Where(r => Elegible(r, dias, ahora)).DistinctBy(r => r.Id).ToArray();
}
