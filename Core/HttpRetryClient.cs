using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    /// <summary>
    /// Reintentos acotados exclusivamente para consultas HTTP GET.
    /// No repetir peticiones con efectos secundarios (POST/PUT/DELETE).
    /// </summary>
    public static class HttpRetryClient
    {
        public const int MaxIntentos = 3;

        public static bool EsEstadoTemporal(HttpStatusCode codigo) =>
            codigo == HttpStatusCode.RequestTimeout || (int)codigo == 429 ||
            codigo == HttpStatusCode.InternalServerError || codigo == HttpStatusCode.BadGateway ||
            codigo == HttpStatusCode.ServiceUnavailable || codigo == HttpStatusCode.GatewayTimeout;

        // 250 ms, 500 ms; espera máxima de 10 s si el servidor solicita Retry-After.
        public static TimeSpan Espera(int intento, TimeSpan? retryAfter = null)
        {
            if (intento < 1) throw new ArgumentOutOfRangeException(nameof(intento));
            var progresiva = TimeSpan.FromMilliseconds(Math.Min(2000, 250 * Math.Pow(2, intento - 1)));
            if (retryAfter is null) return progresiva;
            return retryAfter.Value < TimeSpan.Zero ? TimeSpan.Zero :
                retryAfter.Value > TimeSpan.FromSeconds(10) ? TimeSpan.FromSeconds(10) : retryAfter.Value;
        }

        /// <summary>
        /// El proveedor crea un HttpRequestMessage NUEVO en cada intento. El consumidor
        /// debe disponer la respuesta devuelta. No lee ni almacena el cuerpo.
        /// </summary>
        public static async Task<HttpResponseMessage> EnviarGetAsync(
            HttpClient cliente,
            Func<HttpRequestMessage> crearSolicitud,
            CancellationToken cancelacion,
            HttpCompletionOption completion = HttpCompletionOption.ResponseHeadersRead)
        {
            if (cliente == null) throw new ArgumentNullException(nameof(cliente));
            if (crearSolicitud == null) throw new ArgumentNullException(nameof(crearSolicitud));
            for (int intento = 1; intento <= MaxIntentos; intento++)
            {
                cancelacion.ThrowIfCancellationRequested();
                using var solicitud = crearSolicitud() ?? throw new InvalidOperationException("Solicitud HTTP vacía.");
                if (solicitud.Method != HttpMethod.Get)
                    throw new InvalidOperationException("Los reintentos solo admiten consultas GET.");
                HttpResponseMessage respuesta;
                try
                {
                    respuesta = await cliente.SendAsync(solicitud, completion, cancelacion).ConfigureAwait(false);
                }
                catch (HttpRequestException) when (intento < MaxIntentos && !cancelacion.IsCancellationRequested)
                {
                    await Task.Delay(Espera(intento), cancelacion).ConfigureAwait(false);
                    continue;
                }
                catch (TaskCanceledException) when (intento < MaxIntentos && !cancelacion.IsCancellationRequested)
                {
                    // Timeout del HttpClient, no cancelación solicitada por el usuario.
                    await Task.Delay(Espera(intento), cancelacion).ConfigureAwait(false);
                    continue;
                }

                if (intento == MaxIntentos || !EsEstadoTemporal(respuesta.StatusCode))
                    return respuesta;

                TimeSpan? retryAfter = respuesta.Headers.RetryAfter?.Delta;
                if (retryAfter == null && respuesta.Headers.RetryAfter?.Date is DateTimeOffset fecha)
                    retryAfter = fecha - DateTimeOffset.UtcNow;
                respuesta.Dispose();
                await Task.Delay(Espera(intento, retryAfter), cancelacion).ConfigureAwait(false);
            }
            throw new InvalidOperationException("No se pudo realizar la consulta HTTP.");
        }
    }
}
