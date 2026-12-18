#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    /// <summary>
    /// Ajustes de Ollama que necesita la ventana Subir cambios (null = desactivado).
    /// Estilo: «vinetas» (título y viñetas) o «titulo» (solo título). Idioma: «es» o «en».
    /// </summary>
    public sealed record OllamaAjustes(string Servidor, string Modelo,
        string Estilo = OllamaCommitClient.EstiloVinetas, string Idioma = OllamaCommitClient.IdiomaEspanol);

    /// <summary>
    /// Redacta mensajes de commit con un modelo de Ollama que se ejecuta en este equipo.
    /// Solo acepta servidores locales (localhost, 127.0.0.1, ::1): el código nunca sale del PC.
    /// </summary>
    public static class OllamaCommitClient
    {
        public const string ServidorPredeterminado = "http://127.0.0.1:11434";
        public const string ModeloRecomendado = "qwen2.5:7b";
        public const int MaximoCaracteresDiff = 12000;

        // Sin límite propio: los tiempos los controla el CancellationToken de cada llamada.
        private static readonly HttpClient Http = new() { Timeout = Timeout.InfiniteTimeSpan };

        public const string EstiloVinetas = "vinetas";
        public const string EstiloTitulo = "titulo";
        public const string IdiomaEspanol = "es";
        public const string IdiomaIngles = "en";

        /// <summary>
        /// Instrucciones al modelo según el formato y el idioma. Se escriben en ese idioma para que los
        /// modelos pequeños respondan en él. Valores desconocidos o vacíos: título y viñetas en español.
        /// </summary>
        internal static string Instrucciones(string? estilo, string? idioma)
        {
            bool soloTitulo = estilo == EstiloTitulo;
            if (idioma == IdiomaIngles)
                return "You are an assistant that writes Git commit messages in English.\n" +
                    "Reply ONLY with the message, without quotes, code blocks or explanations.\n" +
                    (soloTitulo
                        ? "Format: a single line of at most 72 characters in the form «type: description» " +
                          "(type: feat, fix, docs, test, refactor or chore), with no body and no bullet points.\n" +
                          "Describe the main change."
                        : "Format: a first line of at most 72 characters in the form «type: description» " +
                          "(type: feat, fix, docs, test, refactor or chore), a blank line and then 2 to 6 bullet points " +
                          "starting with «- » explaining what changes and why.\n" +
                          "Describe the behaviour, do not list files one by one.") +
                    " Do not invent changes that are not in the diff. The input may be in Spanish; still write in English.";
            return "Eres un asistente que redacta mensajes de commit de Git en español.\n" +
                "Responde SOLO con el mensaje, sin comillas, sin bloques de código y sin explicaciones.\n" +
                (soloTitulo
                    ? "Formato: una sola línea de como máximo 72 caracteres con el formato «tipo: descripción» " +
                      "(tipo: feat, fix, docs, test, refactor o chore), sin cuerpo y sin viñetas.\n" +
                      "Describe el cambio principal."
                    : "Formato: una primera línea de como máximo 72 caracteres con el formato «tipo: descripción» " +
                      "(tipo: feat, fix, docs, test, refactor o chore), una línea en blanco y después de 2 a 6 viñetas " +
                      "que empiecen por «- » explicando qué cambia y por qué.\n" +
                      "Describe el comportamiento, no enumeres archivos uno a uno.") +
                " No inventes cambios que no estén en el diff.";
        }

        // Orden de las opciones en los desplegables de Configuración > IA local.
        internal static readonly string[] Estilos = { EstiloVinetas, EstiloTitulo };
        internal static readonly string[] Idiomas = { IdiomaEspanol, IdiomaIngles };

        /// <summary>Posición en el desplegable del valor guardado; un valor desconocido o vacío elige la primera opción.</summary>
        internal static int Indice(string[] opciones, string? guardado) => Math.Max(0, Array.IndexOf(opciones, guardado));

        /// <summary>Valor que se guarda para la posición elegida; una posición fuera de rango guarda la primera opción.</summary>
        internal static string Opcion(string[] opciones, int indice) =>
            indice >= 0 && indice < opciones.Length ? opciones[indice] : opciones[0];

        /// <summary>Con «solo título» se conserva únicamente la primera línea, por si el modelo añade cuerpo.</summary>
        internal static string AplicarEstilo(string mensaje, string? estilo)
        {
            if (estilo != EstiloTitulo) return mensaje;
            int fin = mensaje.IndexOfAny(new[] { '\r', '\n' });
            return (fin < 0 ? mensaje : mensaje[..fin]).Trim();
        }

        /// <summary>Devuelve la URI del servidor si es http(s) y apunta a este equipo; si no, null.</summary>
        public static Uri? ValidarServidor(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return null;
            if (!Uri.TryCreate(texto.Trim(), UriKind.Absolute, out var uri)) return null;
            if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) return null;
            if (!string.IsNullOrEmpty(uri.UserInfo)) return null;
            return uri.IsLoopback ? uri : null;
        }

        /// <summary>Recorta el texto a un máximo de caracteres, avisando del recorte.</summary>
        internal static string Recortar(string texto, int maximo)
        {
            if (texto.Length <= maximo) return texto;
            return texto[..maximo] + "\n[… diff recortado: " + (texto.Length - maximo) + " caracteres omitidos]";
        }

        /// <summary>
        /// Construye el texto que recibe el modelo: el borrador sin IA (tipo, título y lista de
        /// archivos con líneas, siempre completo) y el diff, recortado a <paramref name="maximo"/>.
        /// </summary>
        public static string ConstruirPeticionUsuario(string borradorSinIa, string diff, int maximo = MaximoCaracteresDiff)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Borrador automático con la lista completa de archivos y líneas cambiadas:");
            sb.AppendLine(borradorSinIa.Trim());
            sb.AppendLine();
            sb.AppendLine("Cambios (git diff):");
            sb.AppendLine(string.IsNullOrWhiteSpace(diff) ? "(sin diff disponible)" : Recortar(diff.Trim(), maximo));
            sb.AppendLine();
            sb.Append("Redacta el mensaje de commit.");
            return sb.ToString();
        }

        /// <summary>
        /// Contenido de los archivos nuevos sin seguimiento (git diff no los incluye), en formato
        /// parecido a un diff. Solo texto de hasta 1 MB; cada archivo se recorta a <paramref name="maximoPorArchivo"/>.
        /// </summary>
        public static string ContenidoArchivosNuevos(string carpeta, IEnumerable<GitCommitFileSelection.Item> archivos, int maximoPorArchivo = 3000)
        {
            if (string.IsNullOrEmpty(carpeta) || !System.IO.Directory.Exists(carpeta)) return "";
            var sb = new StringBuilder();
            foreach (var a in archivos.Where(x => x.Estado == "??"))
            {
                try
                {
                    var ruta = System.IO.Path.Combine(carpeta, a.Ruta.Replace('/', System.IO.Path.DirectorySeparatorChar));
                    var info = new System.IO.FileInfo(ruta);
                    if (!info.Exists || info.Length > 1024 * 1024) continue;
                    var bytes = System.IO.File.ReadAllBytes(ruta);
                    if (Array.IndexOf(bytes, (byte)0) >= 0) continue; // binario
                    sb.AppendLine("--- archivo nuevo: " + a.Ruta);
                    sb.AppendLine(Recortar(Encoding.UTF8.GetString(bytes), maximoPorArchivo));
                }
                catch (Exception ex) when (ex is System.IO.IOException || ex is UnauthorizedAccessException) { }
            }
            return sb.ToString();
        }

        internal static string CuerpoChat(string modelo, string usuario, bool sinRazonamiento, bool enDirecto = false, string? instrucciones = null)
        {
            var cuerpo = new Dictionary<string, object>
            {
                ["model"] = modelo,
                ["messages"] = new object[]
                {
                    new Dictionary<string, string> { ["role"] = "system", ["content"] = instrucciones ?? Instrucciones(null, null) },
                    new Dictionary<string, string> { ["role"] = "user", ["content"] = usuario },
                },
                ["stream"] = enDirecto,
                ["options"] = new Dictionary<string, object> { ["temperature"] = 0.2, ["num_ctx"] = 8192 },
            };
            if (sinRazonamiento) cuerpo["think"] = false;
            return JsonSerializer.Serialize(cuerpo);
        }

        /// <summary>Extrae message.content de la respuesta y lo limpia (razonamiento, vallas de código, saltos).</summary>
        public static string LeerRespuesta(string json)
        {
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("message", out var mensaje) ||
                !mensaje.TryGetProperty("content", out var contenido) || contenido.ValueKind != JsonValueKind.String)
                throw new InvalidOperationException("Ollama no devolvió ningún mensaje.");
            return Limpiar(contenido.GetString() ?? "");
        }

        /// <summary>
        /// Lee una línea de la respuesta en directo (un objeto JSON por línea): devuelve el trozo de
        /// message.content e indica si es la última. Un error a mitad llega como {"error": "..."}.
        /// </summary>
        internal static string LeerFragmento(string linea, out bool fin)
        {
            using var doc = JsonDocument.Parse(linea);
            var raiz = doc.RootElement;
            if (raiz.TryGetProperty("error", out var error) && error.ValueKind == JsonValueKind.String)
                throw new InvalidOperationException("Ollama: " + error.GetString());
            fin = raiz.TryGetProperty("done", out var hecho) && hecho.ValueKind == JsonValueKind.True;
            return raiz.TryGetProperty("message", out var mensaje) &&
                   mensaje.TryGetProperty("content", out var contenido) && contenido.ValueKind == JsonValueKind.String
                ? contenido.GetString() ?? ""
                : "";
        }

        /// <summary>Acumula los trozos hasta done: true y avisa con el texto acumulado tras cada trozo con contenido.</summary>
        internal static async Task<string> LeerEnDirectoAsync(System.IO.TextReader lector, IProgress<string>? progreso, CancellationToken ct)
        {
            var texto = new StringBuilder();
            string? linea;
            while ((linea = await lector.ReadLineAsync(ct).ConfigureAwait(false)) != null)
            {
                if (string.IsNullOrWhiteSpace(linea)) continue;
                string trozo = LeerFragmento(linea, out bool fin);
                if (trozo.Length > 0)
                {
                    texto.Append(trozo);
                    progreso?.Report(texto.ToString());
                }
                if (fin) break;
            }
            return texto.ToString();
        }

        /// <summary>Texto en directo preparado para un TextBox de Windows (saltos \r\n).</summary>
        internal static string ParaMostrar(string texto) => texto.Replace("\r\n", "\n").Replace("\n", "\r\n");

        internal static string Limpiar(string texto)
        {
            texto = Regex.Replace(texto, @"<think>.*?</think>", "", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            texto = texto.Trim();
            var valla = Regex.Match(texto, @"^```[^\n]*\n(?<cuerpo>.*?)\n?```$", RegexOptions.Singleline);
            if (valla.Success) texto = valla.Groups["cuerpo"].Value;
            texto = Regex.Replace(texto.Trim(), @"^(commit message|mensaje de commit|mensaje)\s*:\s*", "", RegexOptions.IgnoreCase);
            texto = texto.Trim().Trim('"', '«', '»').Trim();
            var lineas = texto.Replace("\r\n", "\n").Split('\n').Select(l => l.TrimEnd());
            return string.Join("\r\n", lineas).Trim();
        }

        /// <summary>
        /// Pide el mensaje al modelo. Con <paramref name="progreso"/>, la respuesta llega en directo y se
        /// avisa con el texto acumulado (sin limpiar); el valor devuelto siempre es el mensaje limpio.
        /// Lanza excepción con un motivo legible si falla.
        /// </summary>
        public static async Task<string> GenerarAsync(OllamaAjustes ajustes, string usuario, CancellationToken ct, IProgress<string>? progreso = null)
        {
            var servidor = ValidarServidor(ajustes.Servidor)
                ?? throw new InvalidOperationException("El servidor de Ollama debe ser una dirección de este equipo (localhost, 127.0.0.1 o ::1).");
            if (string.IsNullOrWhiteSpace(ajustes.Modelo))
                throw new InvalidOperationException("No hay ningún modelo elegido en Configuración > IA local.");
            var url = new Uri(servidor, "api/chat");
            bool enDirecto = progreso != null;
            string instrucciones = Instrucciones(ajustes.Estilo, ajustes.Idioma);

            var (codigo, texto) = await PostAsync(url, CuerpoChat(ajustes.Modelo.Trim(), usuario, true, enDirecto, instrucciones), progreso, ct).ConfigureAwait(false);
            // Versiones antiguas de Ollama o modelos sin razonamiento pueden rechazar "think".
            if (codigo == 400 && texto.Contains("think", StringComparison.OrdinalIgnoreCase))
                (codigo, texto) = await PostAsync(url, CuerpoChat(ajustes.Modelo.Trim(), usuario, false, enDirecto, instrucciones), progreso, ct).ConfigureAwait(false);
            if (codigo == 404)
                throw new InvalidOperationException("El modelo «" + ajustes.Modelo.Trim() + "» no está instalado en Ollama.");
            if (codigo != 200)
                throw new InvalidOperationException("Ollama respondió HTTP " + codigo + ": " + Recortar(MensajeError(texto), 200));
            var mensaje = AplicarEstilo(enDirecto ? Limpiar(texto) : LeerRespuesta(texto), ajustes.Estilo);
            if (mensaje.Length == 0) throw new InvalidOperationException("Ollama devolvió un mensaje vacío.");
            return mensaje;
        }

        /// <summary>Lista los modelos instalados (GET /api/tags).</summary>
        public static async Task<IReadOnlyList<string>> ListarModelosAsync(string servidorTexto, CancellationToken ct)
        {
            var servidor = ValidarServidor(servidorTexto)
                ?? throw new InvalidOperationException("El servidor de Ollama debe ser una dirección de este equipo (localhost, 127.0.0.1 o ::1).");
            using var respuesta = await Http.GetAsync(new Uri(servidor, "api/tags"), ct).ConfigureAwait(false);
            string texto = await respuesta.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
            if (!respuesta.IsSuccessStatusCode)
                throw new InvalidOperationException("Ollama respondió HTTP " + (int)respuesta.StatusCode + ".");
            return LeerModelos(texto);
        }

        internal static IReadOnlyList<string> LeerModelos(string json)
        {
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("models", out var modelos) || modelos.ValueKind != JsonValueKind.Array)
                return Array.Empty<string>();
            return modelos.EnumerateArray()
                .Select(m => m.TryGetProperty("name", out var n) ? n.GetString() ?? "" : "")
                .Where(n => n.Length > 0)
                .OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        // En directo devuelve el contenido acumulado; si no, el JSON completo. Un error HTTP devuelve siempre el cuerpo.
        private static async Task<(int Codigo, string Texto)> PostAsync(Uri url, string json, IProgress<string>? progreso, CancellationToken ct)
        {
            using var contenido = new StringContent(json, Encoding.UTF8, "application/json");
            using var peticion = new HttpRequestMessage(HttpMethod.Post, url) { Content = contenido };
            // ResponseHeadersRead: no esperar a la respuesta entera para empezar a leer los trozos.
            using var respuesta = await Http.SendAsync(peticion, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
            int codigo = (int)respuesta.StatusCode;
            if (progreso == null || codigo != 200)
                return (codigo, await respuesta.Content.ReadAsStringAsync(ct).ConfigureAwait(false));
            using var flujo = await respuesta.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
            using var lector = new System.IO.StreamReader(flujo, Encoding.UTF8);
            return (codigo, await LeerEnDirectoAsync(lector, progreso, ct).ConfigureAwait(false));
        }

        private static string MensajeError(string json)
        {
            try
            {
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("error", out var e) && e.ValueKind == JsonValueKind.String) return e.GetString() ?? json;
            }
            catch (JsonException) { }
            return json;
        }

        /// <summary>Texto breve para el usuario a partir de una excepción de GenerarAsync.</summary>
        public static string Motivo(Exception ex) => ex switch
        {
            HttpRequestException => "Ollama no responde. Comprueba que esté abierto (icono en la bandeja del sistema).",
            OperationCanceledException => "Ollama tardó demasiado en responder.",
            JsonException => "La respuesta de Ollama no tiene el formato esperado.",
            _ => ex.Message,
        };
    }
}
