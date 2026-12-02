#nullable enable
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Op = AOUpdate.Core.GitHubMaintenancePolicy.Operacion;

namespace AOUpdate.Core
{
    // Infraestructura para futuras pantallas de mantenimiento; no contiene endpoints de escritura.
    public sealed class GitHubMaintenanceGuard
    {
        public enum Estado { Cancelada, Iniciada, Aceptada, Rechazada, NoConfirmada }
        public sealed record Resultado(Estado EstadoOperacion, bool AuditoriaCompleta, int? Http);
        public sealed record VistaPrevia(string Repositorio, Op Operacion, string Objetivo, string Consecuencia);
        private sealed record Registro(Guid Id, DateTimeOffset FechaUtc, Op Operacion, string RepositorioHash,
            string ObjetivoHash, Estado EstadoOperacion, int? Http);
        private static readonly object Sync = new();
        private readonly string ruta;
        public GitHubMaintenanceGuard() : this(RutasConfiguracion.Archivo("auditoria-mantenimiento.jsonl")) { }
        public GitHubMaintenanceGuard(string rutaAuditoria) { ruta = Path.GetFullPath(rutaAuditoria); }

        public static VistaPrevia Preparar(string repositorio, Op operacion, string objetivo)
        {
            string repo = GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(repositorio);
            if (!GitHubMaintenancePolicy.Obtener(operacion).Destructiva)
                throw new ArgumentException("La operación no es destructiva.");
            if (string.IsNullOrWhiteSpace(objetivo) || objetivo.Length > 1024 || objetivo.IndexOfAny(new[] { '\r', '\n', '\0' }) >= 0)
                throw new ArgumentException("Objetivo inválido.");
            if (operacion != Op.BorrarTag && (!long.TryParse(objetivo, System.Globalization.NumberStyles.None,
                    System.Globalization.CultureInfo.InvariantCulture, out long id) || id <= 0))
                throw new ArgumentException("Identificador inválido.");
            string consecuencia = operacion switch
            {
                Op.BorrarEjecucion => "Eliminar la ejecución completa de Actions.",
                Op.BorrarLogs => "Eliminar solo los logs de la ejecución de Actions.",
                Op.BorrarRelease => "Eliminar la release; no se elimina su tag automáticamente.",
                Op.BorrarTag => "Eliminar el tag remoto; no se elimina la release automáticamente.",
                _ => throw new ArgumentOutOfRangeException(nameof(operacion))
            };
            return new VistaPrevia(repo, operacion, objetivo, consecuencia);
        }

        // El mismo plan validado se presenta y se entrega al ejecutor. No hay reintentos.
        // Una nueva llamada siempre exige una nueva confirmación. La UI deberá mostrar todos los campos.
        public async Task<Resultado> EjecutarAsync(string repositorio, Op operacion, string objetivo,
            Func<VistaPrevia, bool> confirmar, Func<VistaPrevia, CancellationToken, Task<HttpStatusCode>> ejecutar,
            CancellationToken cancelacion = default)
        {
            var plan = Preparar(repositorio, operacion, objetivo);
            ArgumentNullException.ThrowIfNull(confirmar);
            ArgumentNullException.ThrowIfNull(ejecutar);
            Guid id = Guid.NewGuid();
            if (cancelacion.IsCancellationRequested || !confirmar(plan) || cancelacion.IsCancellationRequested)
                return new Resultado(Estado.Cancelada, Registrar(id, plan, Estado.Cancelada, null), null);
            // Si no podemos registrar el inicio, no permitimos la operación.
            if (!Registrar(id, plan, Estado.Iniciada, null))
                return new Resultado(Estado.Cancelada, false, null);
            Estado estado;
            int? http = null;
            if (cancelacion.IsCancellationRequested)
                estado = Estado.Cancelada;
            else
            {
                try
                {
                    http = (int)await ejecutar(plan, cancelacion).ConfigureAwait(false);
                    estado = http is >= 200 and < 300 ? Estado.Aceptada :
                        http is >= 400 and < 500 && http != 408 ? Estado.Rechazada : Estado.NoConfirmada;
                }
                catch (Exception)
                {
                    // No guardar mensajes libres, cabeceras, URL ni cuerpos de respuesta.
                    // Una interrupción tras iniciar la petición no acredita que no se haya ejecutado.
                    estado = Estado.NoConfirmada;
                }
            }
            return new Resultado(estado, Registrar(id, plan, estado, http), http);
        }

        // Lectura del registro original: conserva las huellas y no intenta reconstruir objetivos eliminados.
        public string HistorialReleases(IEnumerable<string> repositorios)
        {
            var nombres = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (string repo in repositorios)
            {
                try { var normal = GitHubMaintenanceRepositoryCheck.NormalizarRepositorio(repo); nombres[Huella(normal.ToLowerInvariant())] = normal; }
                catch (ArgumentException) { }
            }
            var registros = new Dictionary<Guid, Registro>();
            int ilegibles = 0;
            lock (Sync)
            {
                if (!File.Exists(ruta)) return "No hay registros de auditoría local.";
                foreach (string linea in File.ReadLines(ruta))
                {
                    if (string.IsNullOrWhiteSpace(linea)) continue;
                    try
                    {
                        var r = JsonSerializer.Deserialize<Registro>(linea);
                        if (r == null || r.Id == Guid.Empty || !HuellaValida(r.RepositorioHash) || !HuellaValida(r.ObjetivoHash) ||
                            !Enum.IsDefined(r.Operacion) || !Enum.IsDefined(r.EstadoOperacion) ||
                            (r.Http is int codigo && (codigo < 100 || codigo > 599))) { ilegibles++; continue; }
                        if (r.Operacion is Op.BorrarRelease or Op.BorrarTag) registros[r.Id] = r;
                    }
                    catch (JsonException) { ilegibles++; }
                }
            }
            var texto = new StringBuilder();
            foreach (var r in registros.Values.OrderByDescending(r => r.FechaUtc))
            {
                string repo = nombres.TryGetValue(r.RepositorioHash, out var nombre) ? nombre : "SHA-256 " + r.RepositorioHash;
                texto.AppendLine($"{r.FechaUtc.ToLocalTime():g} | {r.Operacion} | {repo} | {r.EstadoOperacion} | HTTP {r.Http?.ToString() ?? "—"}");
                texto.AppendLine("Objetivo SHA-256: " + r.ObjetivoHash);
                if (r.EstadoOperacion == Estado.Iniciada) texto.AppendLine("Sin resultado final registrado; no repetir sin consultar.");
                if (r.EstadoOperacion == Estado.NoConfirmada) texto.AppendLine("Resultado incierto; no repetir sin consultar.");
            }
            if (registros.Count == 0) texto.AppendLine("No hay operaciones de releases o tags registradas.");
            if (ilegibles > 0) texto.AppendLine($"Aviso: {ilegibles} registros ilegibles.");
            return texto.ToString();
        }

        private static bool HuellaValida(string? valor) => valor is { Length: 64 } &&
            valor.All(c => c is >= '0' and <= '9' or >= 'A' and <= 'F');

        private static string Huella(string valor) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(valor)));
        private bool Registrar(Guid id, VistaPrevia plan, Estado estado, int? http)
        {
            try
            {
                var registro = new Registro(id, DateTimeOffset.UtcNow, plan.Operacion,
                    Huella(plan.Repositorio.ToLowerInvariant()), Huella(plan.Objetivo), estado, http);
                lock (Sync)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(ruta)!);
                    File.AppendAllText(ruta, JsonSerializer.Serialize(registro) + "\n", Encoding.UTF8);
                }
                return true;
            }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }
    }
}
