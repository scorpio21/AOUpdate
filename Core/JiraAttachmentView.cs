using System;
using System.Collections.Generic;
using System.Linq;

namespace AOUpdate.Core
{
    /// <summary>Filtro y ordenación locales de adjuntos; nunca realiza peticiones a Jira.</summary>
    public static class JiraAttachmentView
    {
        public enum Orden { NombreAscendente, NombreDescendente, TamanoAscendente, TamanoDescendente }

        public static IReadOnlyList<JiraIssueAttachments.Adjunto> FiltrarOrdenar(
            IEnumerable<JiraIssueAttachments.Adjunto> adjuntos, string busqueda, Orden orden)
        {
            if (adjuntos == null) throw new ArgumentNullException(nameof(adjuntos));
            if (!Enum.IsDefined(typeof(Orden), orden)) throw new ArgumentOutOfRangeException(nameof(orden));
            var filtro = (busqueda ?? string.Empty).Trim();
            var filtrados = adjuntos.Where(a => filtro.Length == 0 ||
                a.Nombre.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                a.Autor.Contains(filtro, StringComparison.OrdinalIgnoreCase));
            return orden switch
            {
                Orden.NombreAscendente => filtrados.OrderBy(a => a.Nombre, StringComparer.OrdinalIgnoreCase).ThenBy(a => a.Id).ToArray(),
                Orden.NombreDescendente => filtrados.OrderByDescending(a => a.Nombre, StringComparer.OrdinalIgnoreCase).ThenBy(a => a.Id).ToArray(),
                Orden.TamanoAscendente => filtrados.OrderBy(a => a.Tamano).ThenBy(a => a.Nombre, StringComparer.OrdinalIgnoreCase).ThenBy(a => a.Id).ToArray(),
                Orden.TamanoDescendente => filtrados.OrderByDescending(a => a.Tamano).ThenBy(a => a.Nombre, StringComparer.OrdinalIgnoreCase).ThenBy(a => a.Id).ToArray(),
                _ => throw new ArgumentOutOfRangeException(nameof(orden))
            };
        }

        public static long TamanoTotal(IEnumerable<JiraIssueAttachments.Adjunto> adjuntos)
        {
            if (adjuntos == null) throw new ArgumentNullException(nameof(adjuntos));
            return adjuntos.Sum(a => a.Tamano);
        }
    }
}
