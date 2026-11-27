#nullable enable
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    /// <summary>Adaptador de solo lectura para comprobar la API de Bitbucket.</summary>
    public static class BitbucketApi
    {
        public sealed record Resultado(bool Correcto, string Mensaje);

        public static Uri ApiBase(BitbucketCredentialStore.Datos datos)
        {
            var validos = BitbucketCredentialStore.Validar(datos);
            return new Uri(validos.Sitio + (validos.Cloud ? "/2.0/" : "/rest/api/1.0/"));
        }

        // El cliente de producción no sigue redirecciones ni utiliza cookies.
        public static HttpClient CrearCliente() => new(new HttpClientHandler
        {
            AllowAutoRedirect = false, UseCookies = false, UseDefaultCredentials = false
        }) { Timeout = TimeSpan.FromSeconds(20) };

        public static async Task<Resultado> ComprobarAsync(HttpClient http,
            BitbucketCredentialStore.Datos datos, CancellationToken ct)
        {
            var validos = BitbucketCredentialStore.Validar(datos);
            using var solicitud = new HttpRequestMessage(HttpMethod.Get,
                new Uri(ApiBase(validos), validos.Cloud ? "user" : "projects?limit=1"));
            solicitud.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            solicitud.Headers.Authorization = validos.Cloud
                ? new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes(validos.Correo + ":" + validos.Token)))
                : new AuthenticationHeaderValue("Bearer", validos.Token);
            try
            {
                using var respuesta = await http.SendAsync(solicitud, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
                if (!respuesta.IsSuccessStatusCode)
                {
                    var mensaje = respuesta.StatusCode switch
                    {
                        HttpStatusCode.Unauthorized => "Credenciales rechazadas (401). Revisa el token y la cuenta.",
                        HttpStatusCode.Forbidden => "Acceso denegado (403). Revisa los permisos del token.",
                        HttpStatusCode.NotFound => "API no encontrada (404). Revisa la URL y el tipo de Bitbucket.",
                        HttpStatusCode.TooManyRequests => "Límite de solicitudes (429). Inténtalo más tarde.",
                        _ when (int)respuesta.StatusCode >= 300 && (int)respuesta.StatusCode < 400 => "Redirección rechazada. Configura la URL HTTPS definitiva.",
                        _ => $"Bitbucket devolvió HTTP {(int)respuesta.StatusCode}."
                    };
                    return new(false, mensaje);
                }
                using var stream = await respuesta.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
                using var json = await JsonDocument.ParseAsync(stream, cancellationToken: ct).ConfigureAwait(false);
                var raiz = json.RootElement;
                if (raiz.ValueKind != JsonValueKind.Object) return new(false, "Respuesta inesperada de Bitbucket.");
                if (validos.Cloud)
                {
                    if (!raiz.TryGetProperty("uuid", out var uuid) || uuid.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(uuid.GetString()))
                        return new(false, "La API no devolvió una cuenta válida.");
                    return new(true, "Conexión Cloud correcta. Cuenta autenticada; los demás permisos se comprobarán al utilizarlos.");
                }
                if (!raiz.TryGetProperty("values", out var valores) || valores.ValueKind != JsonValueKind.Array)
                    return new(false, "La API no devolvió una lista de proyectos válida.");
                return new(true, "API Server accesible. Si admite acceso anónimo, esto no confirma el token.");
            }
            catch (OperationCanceledException) when (!ct.IsCancellationRequested) { return new(false, "Tiempo de conexión agotado."); }
            catch (HttpRequestException) { return new(false, "No se pudo conectar con Bitbucket. Revisa red, URL y certificado HTTPS."); }
            catch (JsonException) { return new(false, "Bitbucket no devolvió JSON válido."); }
            catch (System.IO.IOException) { return new(false, "No se pudo leer la respuesta de Bitbucket."); }
        }
    }
}
