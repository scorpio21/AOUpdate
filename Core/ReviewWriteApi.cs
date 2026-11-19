using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    // Las escrituras nunca se reintentan: un timeout puede producirse DESPUÉS de publicar.
    public static class ReviewWriteApi
    {
        public enum Accion { Comentario, Aprobar, SolicitarCambios }

        public static Uri CrearUrl(bool gitLab, string servidor, string proyecto, int numero, Accion accion)
        {
            proyecto = ReviewRequestApi.ValidarRuta(proyecto);
            if (numero < 1) throw new ArgumentOutOfRangeException(nameof(numero));
            if (!Enum.IsDefined(typeof(Accion), accion)) throw new ArgumentOutOfRangeException(nameof(accion));
            if (!gitLab)
            {
                if (proyecto.Split('/').Length != 2)
                    throw new ArgumentException("GitHub requiere usuario/repositorio.");
                return new Uri($"https://api.github.com/repos/{proyecto}/" +
                    (accion == Accion.Comentario ? $"issues/{numero}/comments" : $"pulls/{numero}/reviews"));
            }
            if (accion == Accion.SolicitarCambios)
                throw new NotSupportedException("GitLab no admite esta acción mediante el adaptador actual.");
            return new Uri(GitLabApi.ApiBase(servidor),
                $"projects/{Uri.EscapeDataString(proyecto)}/merge_requests/{numero}/" +
                (accion == Accion.Comentario ? "notes" : "approve"));
        }

        public static string CrearContenido(bool gitLab, Accion accion, string texto)
        {
            texto = (texto ?? "").Trim();
            if (texto.Length > 10000 || texto.IndexOf('\0') >= 0)
                throw new ArgumentException("El comentario supera los 10.000 caracteres o contiene caracteres no válidos.");
            if ((accion == Accion.Comentario || accion == Accion.SolicitarCambios) && texto.Length == 0)
                throw new ArgumentException("Escribe un comentario antes de enviarlo.");
            if (gitLab && accion == Accion.SolicitarCambios)
                throw new NotSupportedException("Solicitar cambios no está disponible para GitLab.");
            if (gitLab && accion == Accion.Aprobar && texto.Length > 0)
                throw new ArgumentException("La aprobación de GitLab no admite texto. Publica un comentario por separado.");
            if (accion == Accion.Comentario) return JsonSerializer.Serialize(new { body = texto });
            if (gitLab) return "{}";
            return JsonSerializer.Serialize(new { @event = accion == Accion.Aprobar ? "APPROVE" : "REQUEST_CHANGES", body = texto });
        }

        public static async Task PublicarAsync(HttpClient http, bool gitLab, string servidor, string proyecto,
            int numero, string token, Accion accion, string texto, CancellationToken ct)
        {
            if (http == null) throw new ArgumentNullException(nameof(http));
            if (string.IsNullOrWhiteSpace(token) || token.Length > 2048 ||
                token.IndexOfAny(new[] { '\r', '\n' }) >= 0)
                throw new ArgumentException("Para publicar necesitas un token válido con permisos de escritura.");
            var url = CrearUrl(gitLab, servidor, proyecto, numero, accion);
            var json = CrearContenido(gitLab, accion, texto);
            using var req = new HttpRequestMessage(HttpMethod.Post, url);
            req.Headers.UserAgent.ParseAdd("AOUpdate/1.0");
            if (gitLab) req.Headers.Add("PRIVATE-TOKEN", token.Trim());
            else
            {
                req.Headers.Accept.ParseAdd("application/vnd.github+json");
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.Trim());
            }
            req.Content = new StringContent(json, Encoding.UTF8, "application/json");
            // Una única petición POST, sin HttpRetryClient ni reintentos automáticos.
            using var resp = await http.SendAsync(req, ct).ConfigureAwait(false);
            if (!resp.IsSuccessStatusCode)
                throw new HttpRequestException(await ReviewHttpError.DesdeRespuestaAsync(resp, gitLab, token, ct)
                    .ConfigureAwait(false), null, resp.StatusCode);
        }
    }
}
