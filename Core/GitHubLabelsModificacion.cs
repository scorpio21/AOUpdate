#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace AOUpdate.Core
{
    // Comprobaciones previas a editar o borrar una etiqueta; independiente de WinForms y de la red.
    internal static class GitHubLabelsModificacion
    {
        // Devuelve el motivo por el que no debe escribirse, o null si el inventario sigue vigente.
        // nueva == null significa borrar.
        internal static string? Validar(
            IReadOnlyCollection<GitHubRepositoryLabels.Etiqueta> actuales,
            GitHubRepositoryLabels.Etiqueta original,
            GitHubRepositoryLabels.Etiqueta? nueva)
        {
            if (!actuales.Contains(original))
                return "La etiqueta cambió desde la consulta. Vuelve a consultar antes de continuar.";
            if (nueva != null && actuales.Any(e => e != original && string.Equals(e.Nombre, nueva.Nombre, StringComparison.OrdinalIgnoreCase)))
                return "Ya existe otra etiqueta con ese nombre. Vuelve a consultar.";
            return null;
        }
    }
}
