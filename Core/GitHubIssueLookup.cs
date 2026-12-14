#nullable enable annotations
using System;
using System.Net;
using System.Net.Http;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    /// <summary>Issue #29: consulta de incidencias GitHub públicas o privadas, solo lectura.</summary>
    public static class GitHubIssueLookup
    {
        public sealed record Incidencia(int Numero, string Titulo, string Estado, string Url,
            string Descripcion = "", string Autor = "", string Etiquetas = "", string Asignados = "");
        private static readonly Regex Ruta = new(@"^[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+$", RegexOptions.CultureInvariant);
        private static readonly Regex Numero = new(@"^#?([1-9][0-9]{0,8})$", RegexOptions.CultureInvariant);

        public static int ParsearNumero(string entrada)
        {
            var coincidencia = Numero.Match((entrada ?? "").Trim());
            if (!coincidencia.Success || !int.TryParse(coincidencia.Groups[1].Value, out int numero))
                throw new ArgumentException("Escribe un número de issue válido, por ejemplo #29.");
            return numero;
        }

        public static string ObtenerRepositorio(string remote)
        {
            if (string.IsNullOrWhiteSpace(remote)) throw new ArgumentException("Este repositorio no tiene origen GitHub configurado.");
            string ruta;
            var valor = remote.Trim();
            if (valor.StartsWith("git@github.com:", StringComparison.OrdinalIgnoreCase))
                ruta = valor.Substring("git@github.com:".Length);
            else
            {
                if (!Uri.TryCreate(valor, UriKind.Absolute, out var uri) ||
                    !uri.Host.Equals("github.com", StringComparison.OrdinalIgnoreCase) ||
                    (uri.Scheme != "https" && uri.Scheme != "ssh") ||
                    !string.IsNullOrEmpty(uri.Query) || !string.IsNullOrEmpty(uri.Fragment) ||
                    (uri.Scheme == "https" && !string.IsNullOrEmpty(uri.UserInfo)) ||
                    (uri.Scheme == "ssh" && uri.UserInfo != "git"))
                    throw new ArgumentException("El origen no es un repositorio de github.com compatible.");
                ruta = uri.AbsolutePath.Trim('/');
            }
            ruta = ruta.TrimEnd('/');
            if (ruta.EndsWith(".git", StringComparison.OrdinalIgnoreCase)) ruta = ruta.Substring(0, ruta.Length - 4);
            if (!Ruta.IsMatch(ruta) || ruta.Contains(".."))
                throw new ArgumentException("No se ha podido identificar usuario/repositorio del origen GitHub.");
            return ruta;
        }

        public static Uri CrearUrl(string repositorio, int numero)
        {
            if (string.IsNullOrEmpty(repositorio) || !Ruta.IsMatch(repositorio) || repositorio.Contains("..") || numero < 1)
                throw new ArgumentException("Repositorio o número de issue no válido.");
            return new Uri($"https://api.github.com/repos/{repositorio}/issues/{numero}");
        }

        public static Incidencia Parsear(string json, int numero)
        {
            using var documento = JsonDocument.Parse(json);
            var raiz = documento.RootElement;
            if (raiz.ValueKind != JsonValueKind.Object || raiz.TryGetProperty("pull_request", out _))
                throw new FormatException("El número indicado no corresponde a una issue (podría ser un pull request).");
            if (!raiz.TryGetProperty("number", out var n) || !n.TryGetInt32(out int recibido) || recibido != numero ||
                !raiz.TryGetProperty("title", out var titulo) || titulo.ValueKind != JsonValueKind.String ||
                !raiz.TryGetProperty("state", out var estado) || estado.ValueKind != JsonValueKind.String ||
                !raiz.TryGetProperty("html_url", out var enlace) || enlace.ValueKind != JsonValueKind.String)
                throw new FormatException("GitHub devolvió una incidencia incompleta.");
            var url = enlace.GetString() ?? "";
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != "https" ||
                !uri.Host.Equals("github.com", StringComparison.OrdinalIgnoreCase) || !string.IsNullOrEmpty(uri.UserInfo))
                throw new FormatException("GitHub devolvió una URL no válida.");
            string descripcion = raiz.TryGetProperty("body", out var cuerpo) && cuerpo.ValueKind == JsonValueKind.String
                ? cuerpo.GetString() ?? "" : "";
            string autor = "";
            if (raiz.TryGetProperty("user", out var usuario) && usuario.ValueKind == JsonValueKind.Object &&
                usuario.TryGetProperty("login", out var login) && login.ValueKind == JsonValueKind.String)
                autor = login.GetString() ?? "";
            var etiquetas = new List<string>();
            if (raiz.TryGetProperty("labels", out var labels) && labels.ValueKind == JsonValueKind.Array)
            {
                foreach (var label in labels.EnumerateArray())
                    if (label.ValueKind == JsonValueKind.Object &&
                        label.TryGetProperty("name", out var nombre) && nombre.ValueKind == JsonValueKind.String)
                        etiquetas.Add(nombre.GetString() ?? "");
            }
            var asignados = new List<string>();
            if (raiz.TryGetProperty("assignees", out var personas) && personas.ValueKind == JsonValueKind.Array)
            {
                foreach (var persona in personas.EnumerateArray())
                    if (persona.ValueKind == JsonValueKind.Object &&
                        persona.TryGetProperty("login", out var nombreUsuario) && nombreUsuario.ValueKind == JsonValueKind.String)
                        asignados.Add(nombreUsuario.GetString() ?? "");
            }
            return new Incidencia(numero, titulo.GetString() ?? "", estado.GetString() ?? "", url,
                descripcion, autor, string.Join(", ", etiquetas), string.Join(", ", asignados));
        }

        /// <summary>Filtra las incidencias ya descargadas sin realizar llamadas adicionales a GitHub.</summary>
        public static IReadOnlyList<Incidencia> FiltrarAbiertas(IEnumerable<Incidencia> incidencias, string? texto)
        {
            if (incidencias == null) throw new ArgumentNullException(nameof(incidencias));
            var busqueda = (texto ?? "").Trim();
            if (busqueda.Length == 0) return new List<Incidencia>(incidencias);
            var numero = busqueda.TrimStart('#');
            var resultado = new List<Incidencia>();
            foreach (var incidencia in incidencias)
                if ((numero.Length > 0 && incidencia.Numero.ToString() == numero) ||
                    incidencia.Titulo.Contains(busqueda, StringComparison.OrdinalIgnoreCase) ||
                    incidencia.Etiquetas.Contains(busqueda, StringComparison.OrdinalIgnoreCase) ||
                    incidencia.Asignados.Contains(busqueda, StringComparison.OrdinalIgnoreCase))
                    resultado.Add(incidencia);
            return resultado;
        }

        /// <summary>Lista páginas de incidencias abiertas, excluyendo pull requests.</summary>
        public static Uri CrearUrlAbiertas(string repositorio, int pagina = 1) => CrearUrlListado(repositorio, "open", pagina);

        public static Uri CrearUrlListado(string repositorio, string estado, int pagina = 1)
        {
            if (estado != "open" && estado != "closed") throw new ArgumentException("Estado no válido.");
            if (pagina < 1 || pagina > 5) throw new ArgumentOutOfRangeException(nameof(pagina));
            if (string.IsNullOrEmpty(repositorio) || !Ruta.IsMatch(repositorio) || repositorio.Contains(".."))
                throw new ArgumentException("Repositorio GitHub no válido.");
            return new Uri($"https://api.github.com/repos/{repositorio}/issues?state={estado}&per_page=100" +
                (pagina == 1 ? "" : $"&page={pagina}"));
        }

        public static IReadOnlyList<Incidencia> ParsearAbiertas(string json) => ParsearListado(json, "open");

        public static IReadOnlyList<Incidencia> ParsearListado(string json, string estado)
        {
            if (estado != "open" && estado != "closed") throw new ArgumentException("Estado no válido.");
            using var documento = JsonDocument.Parse(json);
            if (documento.RootElement.ValueKind != JsonValueKind.Array)
                throw new FormatException("GitHub no devolvió una lista de incidencias.");
            var resultado = new List<Incidencia>();
            foreach (var entrada in documento.RootElement.EnumerateArray())
            {
                if (entrada.ValueKind != JsonValueKind.Object || entrada.TryGetProperty("pull_request", out _)) continue;
                if (!entrada.TryGetProperty("number", out var numero) || !numero.TryGetInt32(out int n))
                    throw new FormatException("Issue incompleta en la lista.");
                var issue = Parsear(entrada.GetRawText(), n);
                if (issue.Estado == estado) resultado.Add(issue);
            }
            return resultado;
        }

        // Conserva el tipo de excepción existente y permite clasificar el error
        // sin analizar mensajes potencialmente localizados o procedentes de una API.
        private static InvalidOperationException ErrorAutenticacion(HttpStatusCode estado, string mensaje)
        {
            var error = new InvalidOperationException(mensaje);
            error.Data["HttpStatusCode"] = estado;
            return error;
        }

        public static Task<IReadOnlyList<Incidencia>> ListarAbiertasAsync(
            HttpClient http, string repositorio, CancellationToken token, string? credencial = null,
            Action<DateTimeOffset>? alDetectarVencimiento = null) => ListarAsync(http, repositorio, "open", token, credencial, alDetectarVencimiento);

        public static async Task<IReadOnlyList<Incidencia>> ListarAsync(
            HttpClient http, string repositorio, string estado, CancellationToken token, string? credencial = null,
            Action<DateTimeOffset>? alDetectarVencimiento = null)
        {
            if (!string.IsNullOrWhiteSpace(credencial) && (credencial.Length > 2048 ||
                credencial.IndexOfAny(new[] { '\r', '\n' }) >= 0))
                throw new ArgumentException("Token de GitHub no válido.");
            var todas = new List<Incidencia>();
            var numeros = new HashSet<int>();
            // GitHub devuelve hasta 100 entradas por página; los pull requests también
            // cuentan para el tamaño de página, aunque no se muestran en el selector.
            for (int pagina = 1; pagina <= 5; pagina++)
            {
                using var solicitud = new HttpRequestMessage(HttpMethod.Get, CrearUrlListado(repositorio, estado, pagina));
                if (!string.IsNullOrWhiteSpace(credencial))
                    solicitud.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", credencial.Trim());
                solicitud.Headers.UserAgent.ParseAdd("AOUpdate/1.0");
                solicitud.Headers.Accept.ParseAdd("application/vnd.github+json");
                using var respuesta = await http.SendAsync(solicitud, token).ConfigureAwait(false);
                if (respuesta.StatusCode == HttpStatusCode.NotFound)
                    throw new InvalidOperationException("Repositorio no encontrado o sin acceso (404). Revisa el token y sus permisos.");
                if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
                    throw ErrorAutenticacion(respuesta.StatusCode, "GitHub rechazó el token (401).");
                if (respuesta.StatusCode == HttpStatusCode.Forbidden)
                    throw ErrorAutenticacion(respuesta.StatusCode, "Acceso denegado por GitHub (403). Revisa permisos Issues: Read.");
                if (!respuesta.IsSuccessStatusCode)
                    throw new InvalidOperationException($"GitHub devolvió HTTP {(int)respuesta.StatusCode}.");
                string json = await respuesta.Content.ReadAsStringAsync(token).ConfigureAwait(false);
                using var paginaJson = JsonDocument.Parse(json);
                if (paginaJson.RootElement.ValueKind != JsonValueKind.Array)
                    throw new FormatException("GitHub no devolvió una lista de incidencias.");
                int entradasRecibidas = paginaJson.RootElement.GetArrayLength();
                if (entradasRecibidas > 100)
                    throw new FormatException("GitHub devolvió más de 100 elementos en una página.");
                foreach (var issue in ParsearListado(json, estado))
                    if (numeros.Add(issue.Numero)) todas.Add(issue);
                // Solo comunicar una fecha en respuestas correctas, con token y JSON válido.
                if (alDetectarVencimiento != null)
                {
                    var fecha = TokenExpiryPolicy.LeerGitHub(respuesta, !string.IsNullOrWhiteSpace(credencial));
                    if (fecha.HasValue) alDetectarVencimiento(fecha.Value);
                }
                if (entradasRecibidas < 100) break;
            }
            return todas;
        }

        public static async Task<Incidencia> ConsultarAsync(HttpClient http, string repositorio, int numero, CancellationToken token,
            string? credencial = null, Action<DateTimeOffset>? alDetectarVencimiento = null)
        {
            if (!string.IsNullOrWhiteSpace(credencial) && (credencial.Length > 2048 ||
                credencial.IndexOfAny(new[] { '\r', '\n' }) >= 0))
                throw new ArgumentException("Token de GitHub no válido.");
            using var solicitud = new HttpRequestMessage(HttpMethod.Get, CrearUrl(repositorio, numero));
            if (!string.IsNullOrWhiteSpace(credencial))
                solicitud.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", credencial.Trim());
            solicitud.Headers.UserAgent.ParseAdd("AOUpdate/1.0");
            solicitud.Headers.Accept.ParseAdd("application/vnd.github+json");
            using var respuesta = await http.SendAsync(solicitud, token).ConfigureAwait(false);
            if (respuesta.StatusCode == HttpStatusCode.NotFound)
                throw new InvalidOperationException(string.IsNullOrWhiteSpace(credencial)
                    ? "Issue no encontrada o sin acceso (404). Si el repositorio es privado, introduce un token con permiso de lectura."
                    : "Issue no encontrada o token sin acceso (404). Comprueba el repositorio y permisos Issues: Read.");
            if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
                throw ErrorAutenticacion(respuesta.StatusCode, "GitHub rechazó la autenticación (401). Revisa el token.");
            if (respuesta.StatusCode == HttpStatusCode.Forbidden)
                throw ErrorAutenticacion(respuesta.StatusCode, "GitHub denegó el acceso (403). Revisa permisos Issues: Read o límites de API.");
            if (!respuesta.IsSuccessStatusCode)
                throw new InvalidOperationException($"GitHub devolvió HTTP {(int)respuesta.StatusCode}.");
            var json = await respuesta.Content.ReadAsStringAsync(token).ConfigureAwait(false);
            var issue = Parsear(json, numero);
            // No interpretar cabeceras en respuestas fallidas o datos que no se pudieron validar.
            if (alDetectarVencimiento != null)
            {
                var fecha = TokenExpiryPolicy.LeerGitHub(respuesta, !string.IsNullOrWhiteSpace(credencial));
                if (fecha.HasValue) alDetectarVencimiento(fecha.Value);
            }
            return issue;
        }
    }
}
