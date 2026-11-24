#nullable enable annotations
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace AOUpdate.Core
{
    /// <summary>Filtros y exportación seguros del registro local de auditoría (issue #26).</summary>
    public static class GitAuditReport
    {
        public static IReadOnlyList<GitAuditTrail.Entry> Filtrar(
            IEnumerable<GitAuditTrail.Entry> entradas, DateTime? desde, DateTime? hasta,
            string? repositorio, string? operacion, string? resultado, string? usuario = null, bool incluirSinUsuario = true)
        {
            if (entradas == null) throw new ArgumentNullException(nameof(entradas));
            if (desde.HasValue && hasta.HasValue && desde.Value.Date > hasta.Value.Date)
                throw new ArgumentException("La fecha inicial no puede superar la final.");
            return entradas.Where(e =>
                (incluirSinUsuario || !string.IsNullOrWhiteSpace(e.Usuario)) &&
                (!desde.HasValue || e.FechaUtc.ToLocalTime().Date >= desde.Value.Date) &&
                (!hasta.HasValue || e.FechaUtc.ToLocalTime().Date <= hasta.Value.Date) &&
                (string.IsNullOrWhiteSpace(repositorio) || e.Repositorio.Contains(repositorio.Trim(), StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrWhiteSpace(usuario) || (e.Usuario ?? "").Contains(usuario.Trim(), StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrWhiteSpace(operacion) || operacion == "Todas" || string.Equals(e.Operacion, operacion, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrWhiteSpace(resultado) || resultado == "Todos" || string.Equals(e.Resultado, resultado, StringComparison.OrdinalIgnoreCase)))
                .OrderByDescending(e => e.FechaUtc).ToArray();
        }

        // Previene que hojas de cálculo ejecuten celdas con fórmulas; siempre se exportan como texto.
        private static string Celda(string? valor)
        {
            var v = (valor ?? "").Replace("\r", " ").Replace("\n", " ");
            if (v.Length > 0 && (v[0] == '=' || v[0] == '+' || v[0] == '-' || v[0] == '@' ||
                                 v[0] == '\t' || v[0] == '\'' || char.IsControl(v[0])))
                v = "'" + v;
            return "\"" + v.Replace("\"", "\"\"") + "\"";
        }

        public static string CrearCsv(IEnumerable<GitAuditTrail.Entry> entradas)
        {
            if (entradas == null) throw new ArgumentNullException(nameof(entradas));
            var sb = new StringBuilder("Fecha local;Repositorio;Operación;Resultado;Usuario;Código Git;Diagnóstico\r\n");
            foreach (var e in entradas)
            {
                sb.Append(Celda(e.FechaUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture))).Append(';')
                  .Append(Celda(e.Repositorio)).Append(';').Append(Celda(e.Operacion)).Append(';')
                  .Append(Celda(e.Resultado)).Append(';').Append(Celda(e.Usuario)).Append(';').Append(Celda(e.CodigoSalida?.ToString(CultureInfo.InvariantCulture)))
                  .Append(';').Append(Celda(e.Categoria)).Append("\r\n");
            }
            return sb.ToString();
        }

        public static void ExportarCsv(string ruta, IEnumerable<GitAuditTrail.Entry> entradas)
        {
            if (string.IsNullOrWhiteSpace(ruta)) throw new ArgumentException("Selecciona una ruta para exportar.");
            // UTF-8 con BOM para Excel. No se incluyen tokens, argumentos ni salidas de Git.
            File.WriteAllText(ruta, CrearCsv(entradas), new UTF8Encoding(true));
        }
    }
}
