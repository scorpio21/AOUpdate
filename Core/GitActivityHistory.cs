using System;
using System.Collections.Generic;
using System.Linq;

namespace AOUpdate.Core
{
    // Historial de actividad por ruta del repositorio, solo durante la sesión.
    // No depende de Windows Forms; se puede verificar con pruebas unitarias.
    public sealed class GitActivityHistory
    {
        private readonly Dictionary<string, List<GitActivityEntry>> historial =
            new Dictionary<string, List<GitActivityEntry>>(StringComparer.OrdinalIgnoreCase);

        public void Guardar(string ruta, IEnumerable<GitActivityEntry> entradas)
        {
            if (string.IsNullOrWhiteSpace(ruta)) return;
            historial[ruta] = entradas.ToList();
        }

        public IReadOnlyList<GitActivityEntry> Obtener(string ruta)
        {
            if (string.IsNullOrWhiteSpace(ruta) || !historial.TryGetValue(ruta, out var entradas))
                return Array.Empty<GitActivityEntry>();
            // Una copia evita que el consumidor modifique el historial del repositorio.
            return entradas.ToArray();
        }

        public void Quitar(string ruta)
        {
            if (!string.IsNullOrWhiteSpace(ruta)) historial.Remove(ruta);
        }
    }

    public sealed record GitActivityEntry(string Icono, string Texto);
}
