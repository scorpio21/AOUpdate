#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    /// <summary>Adjuntos de incidencias Jira Cloud v3; no registra ni persiste credenciales.</summary>
    public static class JiraIssueAttachments
    {
        public sealed record Adjunto(long Id, string Nombre, long Tamano, string Autor);
        public const long MaximoSubida = 25L * 1024 * 1024;

        public static Uri UrlListado(string sitio, string clave) =>
            new(JiraIssueLookup.ValidarSitio(sitio), "rest/api/3/issue/" + JiraIssueLookup.ValidarClave(clave) + "?fields=attachment");
        public static Uri UrlSubida(string sitio, string clave) =>
            new(JiraIssueLookup.ValidarSitio(sitio), "rest/api/3/issue/" + JiraIssueLookup.ValidarClave(clave) + "/attachments");
        public static Uri UrlEliminacion(string sitio, long id)
        {
            if (id <= 0) throw new ArgumentException("Identificador de adjunto inválido.");
            return new Uri(JiraIssueLookup.ValidarSitio(sitio), "rest/api/3/attachment/" + id);
        }

        public static Uri UrlDescarga(string sitio, long id)
        {
            if (id <= 0) throw new ArgumentException("Identificador de adjunto inválido.");
            return new Uri(JiraIssueLookup.ValidarSitio(sitio), "rest/api/3/attachment/content/" + id);
        }

        public static IReadOnlyList<Adjunto> ParsearListado(string json, string clave)
        {
            using var doc = JsonDocument.Parse(json);
            var raiz = doc.RootElement;
            if (!raiz.TryGetProperty("key", out var key) || key.ValueKind != JsonValueKind.String ||
                !string.Equals(key.GetString(), JiraIssueLookup.ValidarClave(clave), StringComparison.OrdinalIgnoreCase) ||
                !raiz.TryGetProperty("fields", out var campos) || campos.ValueKind != JsonValueKind.Object ||
                !campos.TryGetProperty("attachment", out var adjuntos) || adjuntos.ValueKind != JsonValueKind.Array)
                throw new FormatException("Jira no devolvió el listado de adjuntos esperado.");
            var resultado = new List<Adjunto>();
            foreach (var item in adjuntos.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.Object || !item.TryGetProperty("id", out var idJson) ||
                    !long.TryParse(idJson.ValueKind == JsonValueKind.String ? idJson.GetString() : idJson.ToString(), out var id) || id <= 0 ||
                    !item.TryGetProperty("filename", out var nombreJson) || nombreJson.ValueKind != JsonValueKind.String ||
                    !item.TryGetProperty("size", out var sizeJson) || !sizeJson.TryGetInt64(out var size) || size < 0)
                    throw new FormatException("Jira devolvió un adjunto incompleto.");
                string autor = "";
                if (item.TryGetProperty("author", out var autorJson) && autorJson.ValueKind == JsonValueKind.Object &&
                    autorJson.TryGetProperty("displayName", out var display) && display.ValueKind == JsonValueKind.String)
                    autor = display.GetString() ?? "";
                resultado.Add(new Adjunto(id, nombreJson.GetString() ?? "", size, autor));
            }
            return resultado;
        }

        private static void Autenticar(HttpRequestMessage req, string correo, string token)
        {
            if (string.IsNullOrWhiteSpace(correo) || !correo.Contains('@') || correo.Any(char.IsControl) ||
                string.IsNullOrWhiteSpace(token) || token.Any(char.IsControl))
                throw new ArgumentException("Credenciales de Jira inválidas.");
            req.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes(correo.Trim() + ":" + token.Trim())));
        }

        private static void Comprobar(HttpResponseMessage respuesta)
        {
            if (respuesta.IsSuccessStatusCode) return;
            throw new HttpRequestException(respuesta.StatusCode switch
            {
                HttpStatusCode.BadRequest => "Jira rechazó el adjunto o su formato (400).",
                HttpStatusCode.Unauthorized => "Las credenciales de Jira no son válidas (401).",
                HttpStatusCode.Forbidden => "Sin permisos de Jira para esta operación (403). Para eliminar, necesitas permiso para borrar adjuntos propios o todos los adjuntos.",
                HttpStatusCode.NotFound => "Adjunto o incidencia no disponible (404).",
                HttpStatusCode.RequestEntityTooLarge => "El archivo supera el límite permitido en Jira (413).",
                (HttpStatusCode)429 => "Jira ha limitado las peticiones (429).",
                _ => "Jira devolvió HTTP " + (int)respuesta.StatusCode + "."
            });
        }

        public static async Task<IReadOnlyList<Adjunto>> ListarAsync(HttpClient http, string sitio, string clave, string correo, string token, CancellationToken ct = default)
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, UrlListado(sitio, clave));
            Autenticar(req, correo, token);
            using var res = await http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
            Comprobar(res);
            return ParsearListado(await res.Content.ReadAsStringAsync(ct).ConfigureAwait(false), clave);
        }

        public static async Task SubirAsync(HttpClient http, string sitio, string clave, string correo, string token, string archivo, CancellationToken ct = default)
        {
            var info = new FileInfo(archivo);
            if (!info.Exists) throw new FileNotFoundException("No se encuentra el archivo seleccionado.", archivo);
            if (info.Length == 0 || info.Length > MaximoSubida)
                throw new ArgumentException("Selecciona un archivo de entre 1 byte y 25 MB.");
            using var req = new HttpRequestMessage(HttpMethod.Post, UrlSubida(sitio, clave));
            Autenticar(req, correo, token);
            req.Headers.TryAddWithoutValidation("X-Atlassian-Token", "no-check");
            using var multipart = new MultipartFormDataContent();
            using var stream = new FileStream(archivo, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, true);
            multipart.Add(new StreamContent(stream), "file", Path.GetFileName(archivo));
            req.Content = multipart;
            using var res = await http.SendAsync(req, ct).ConfigureAwait(false);
            Comprobar(res);
        }

        /// <summary>Máximo preventivo de archivos por lote, con un límite individual de 25 MB.</summary>
        public const int MaximoArchivosPorLote = 20;

        /// <summary>
        /// Valida el lote completo antes de subir el primer archivo para evitar cargas
        /// parciales por rutas inexistentes, duplicadas o tamaños no admitidos.
        /// </summary>
        public static IReadOnlyList<string> ValidarLote(IReadOnlyList<string> archivos)
        {
            if (archivos == null || archivos.Count == 0)
                throw new ArgumentException("Selecciona uno o varios archivos para subir.", nameof(archivos));
            if (archivos.Count > MaximoArchivosPorLote)
                throw new ArgumentException($"Puedes subir un máximo de {MaximoArchivosPorLote} archivos por lote.", nameof(archivos));

            var rutas = new List<string>(archivos.Count);
            var unicas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string ruta in archivos)
            {
                if (string.IsNullOrWhiteSpace(ruta))
                    throw new ArgumentException("Hay una ruta de archivo vacía.", nameof(archivos));
                string completa = Path.GetFullPath(ruta);
                if (!unicas.Add(completa))
                    throw new ArgumentException("Hay archivos repetidos en la selección.", nameof(archivos));
                var info = new FileInfo(completa);
                if (!info.Exists)
                    throw new FileNotFoundException("No se encuentra uno de los archivos seleccionados.", completa);
                if (info.Length == 0 || info.Length > MaximoSubida)
                    throw new ArgumentException($"'{info.Name}' debe tener entre 1 byte y 25 MB.", nameof(archivos));
                rutas.Add(completa);
            }
            return rutas;
        }

        /// <summary>
        /// Sube archivos secuencialmente. Si falla uno, se detiene y notifica cuántos
        /// ya fueron subidos; Jira no permite deshacer automáticamente ese lote.
        /// </summary>
        public static async Task<int> SubirLoteAsync(HttpClient http, string sitio, string clave,
            string correo, string token, IReadOnlyList<string> archivos,
            Action<int, int, string>? progreso = null, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            var rutas = ValidarLote(archivos);
            int completados = 0;
            foreach (string ruta in rutas)
            {
                ct.ThrowIfCancellationRequested();
                progreso?.Invoke(completados + 1, rutas.Count, Path.GetFileName(ruta));
                try
                {
                    await SubirAsync(http, sitio, clave, correo, token, ruta, ct);
                    completados++;
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex) when (ex is HttpRequestException or IOException or UnauthorizedAccessException)
                {
                    throw new IOException($"Se subieron {completados} de {rutas.Count} archivos. " +
                        $"Falló '{Path.GetFileName(ruta)}': {ex.Message}", ex);
                }
            }
            return completados;
        }

        /// <summary>Elimina un adjunto por id. Jira valida los permisos propios o globales del proyecto.</summary>
        public static async Task EliminarAsync(HttpClient http, string sitio, long id, string correo, string token, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            using var req = new HttpRequestMessage(HttpMethod.Delete, UrlEliminacion(sitio, id));
            Autenticar(req, correo, token);
            using var res = await http.SendAsync(req, ct).ConfigureAwait(false);
            Comprobar(res);
        }

        /// <summary>Comprueba una selección múltiple antes de eliminar adjuntos de forma irreversible.</summary>
        public static IReadOnlyList<Adjunto> PrepararEliminacionLote(IReadOnlyList<Adjunto> seleccionados)
        {
            if (seleccionados == null || seleccionados.Count < 2)
                throw new ArgumentException("Selecciona al menos dos adjuntos para eliminar.", nameof(seleccionados));
            if (seleccionados.Count > MaximoArchivosPorLote)
                throw new ArgumentException($"Puedes eliminar como máximo {MaximoArchivosPorLote} adjuntos por lote.", nameof(seleccionados));
            var ids = new HashSet<long>();
            var plan = new List<Adjunto>(seleccionados.Count);
            foreach (var adjunto in seleccionados)
            {
                if (adjunto == null || adjunto.Id <= 0 || string.IsNullOrWhiteSpace(adjunto.Nombre) || !ids.Add(adjunto.Id))
                    throw new ArgumentException("La selección contiene adjuntos sin nombre, con identificador inválido o duplicados.", nameof(seleccionados));
                plan.Add(adjunto);
            }
            return plan;
        }

        /// <summary>
        /// Elimina secuencialmente. Una eliminación ya confirmada por Jira no se puede deshacer.
        /// Informa del número completado cuando Jira rechaza una petición posterior.
        /// </summary>
        public static async Task<int> EliminarLoteAsync(HttpClient http, string sitio,
            string correo, string token, IReadOnlyList<Adjunto> seleccionados,
            Action<int, int, string>? progreso = null, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            var plan = PrepararEliminacionLote(seleccionados);
            int completados = 0;
            foreach (var adjunto in plan)
            {
                ct.ThrowIfCancellationRequested();
                progreso?.Invoke(completados + 1, plan.Count, adjunto.Nombre);
                try
                {
                    await EliminarAsync(http, sitio, adjunto.Id, correo, token, ct).ConfigureAwait(false);
                    completados++;
                }
                catch (OperationCanceledException) { throw; }
                catch (HttpRequestException ex)
                {
                    throw new HttpRequestException($"Se eliminaron {completados} de {plan.Count} adjuntos. " +
                        $"Falló '{adjunto.Nombre}': {ex.Message}", ex);
                }
            }
            return completados;
        }

        /// <summary>Plan de descarga validado antes de enviar la primera petición HTTP.</summary>
        public sealed record DescargaPlan(Adjunto Archivo, string Destino);

        public static IReadOnlyList<DescargaPlan> PrepararDescargaLote(
            IReadOnlyList<Adjunto> seleccionados, string carpeta)
        {
            if (seleccionados == null || seleccionados.Count == 0)
                throw new ArgumentException("Selecciona al menos un adjunto para descargar.", nameof(seleccionados));
            if (string.IsNullOrWhiteSpace(carpeta) || !Directory.Exists(carpeta))
                throw new DirectoryNotFoundException("La carpeta de descarga no existe.");
            string directorio = Path.GetFullPath(carpeta);
            var nombres = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var ids = new HashSet<long>();
            var plan = new List<DescargaPlan>(seleccionados.Count);
            foreach (Adjunto adjunto in seleccionados)
            {
                string nombre = adjunto.Nombre;
                if (adjunto.Id <= 0 || string.IsNullOrWhiteSpace(nombre) ||
                    nombre == "." || nombre == ".." ||
                    nombre != Path.GetFileName(nombre) || nombre.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
                    nombre.Contains('\\') || nombre.Contains('/') || nombre.EndsWith(' ') || nombre.EndsWith('.') ||
                    !ids.Add(adjunto.Id))
                    throw new ArgumentException("La selección contiene un adjunto con nombre o identificador no válido.");
                if (!nombres.Add(nombre))
                    throw new IOException("Hay adjuntos con el mismo nombre en la selección: " + nombre);
                string destino = Path.Combine(directorio, nombre);
                if (File.Exists(destino) || Directory.Exists(destino))
                    throw new IOException("Ya existe un archivo o carpeta de destino: " + nombre + ". No se sobrescribirá.");
                plan.Add(new DescargaPlan(adjunto, destino));
            }
            return plan;
        }

        /// <summary>Descarga secuencial con validación anticipada y aviso de descargas parciales.</summary>
        public static async Task<int> DescargarLoteAsync(HttpClient http, string sitio,
            string correo, string token, IReadOnlyList<Adjunto> seleccionados, string carpeta,
            Action<int, int, string>? progreso = null, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            var plan = PrepararDescargaLote(seleccionados, carpeta);
            int completados = 0;
            foreach (var entrada in plan)
            {
                ct.ThrowIfCancellationRequested();
                progreso?.Invoke(completados + 1, plan.Count, entrada.Archivo.Nombre);
                try
                {
                    await DescargarAsync(http, sitio, entrada.Archivo.Id, correo, token, entrada.Destino, ct);
                    completados++;
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex) when (ex is HttpRequestException or IOException or UnauthorizedAccessException)
                {
                    throw new IOException($"Se descargaron {completados} de {plan.Count} archivos. " +
                        $"Falló '{entrada.Archivo.Nombre}': {ex.Message}", ex);
                }
            }
            return completados;
        }

        public static async Task DescargarAsync(HttpClient http, string sitio, long id, string correo, string token, string destino, CancellationToken ct = default)
        {
            if (File.Exists(destino)) throw new IOException("Ya existe un archivo con ese nombre. Elige otro destino.");
            string? carpeta = Path.GetDirectoryName(Path.GetFullPath(destino));
            if (string.IsNullOrEmpty(carpeta) || !Directory.Exists(carpeta)) throw new DirectoryNotFoundException("La carpeta de destino no existe.");
            using var req = new HttpRequestMessage(HttpMethod.Get, UrlDescarga(sitio, id));
            Autenticar(req, correo, token);
            using var res = await http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
            Comprobar(res);
            // CreateNew impide sobrescrituras incluso si el archivo aparece mientras se descarga.
            using var archivo = new FileStream(destino, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true);
            try
            {
                await res.Content.CopyToAsync(archivo, ct).ConfigureAwait(false);
                await archivo.FlushAsync(ct).ConfigureAwait(false);
            }
            catch
            {
                archivo.Dispose();
                File.Delete(destino);
                throw;
            }
        }
    }
}
