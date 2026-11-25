#nullable enable
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    public sealed class RemotoProyectoGitHub
    {
        private readonly HttpClient http;
        private readonly string token;
        public RemotoProyectoGitHub(HttpClient http, string token)
        {
            this.http = http ?? throw new ArgumentNullException(nameof(http));
            this.token = string.IsNullOrWhiteSpace(token) ? throw new ArgumentException("Introduce un token GitHub.") : token;
        }
        public static string ValidarNombre(string nombre)
        {
            if (string.IsNullOrEmpty(nombre) || nombre.Length > 100 || !Regex.IsMatch(nombre, @"\A[A-Za-z0-9._-]+\z") || nombre == "." || nombre == ".." || nombre.EndsWith(".git", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Nombre de repositorio no válido.");
            return nombre;
        }
        private static string ValidarPropietario(string? propietario)
        {
            if (string.IsNullOrEmpty(propietario) || !Regex.IsMatch(propietario, @"\A[A-Za-z0-9-]+\z")) throw new ArgumentException("Propietario GitHub no válido.");
            return propietario;
        }
        public static string Url(string propietario, string nombre) => $"https://github.com/{ValidarPropietario(propietario)}/{ValidarNombre(nombre)}.git";
        private async Task<(HttpStatusCode Estado, string Cuerpo)> Enviar(HttpMethod metodo, string ruta, CancellationToken ct, object? datos = null)
        {
            ct.ThrowIfCancellationRequested();
            using var req = new HttpRequestMessage(metodo, "https://api.github.com/" + ruta);
            req.Headers.UserAgent.ParseAdd("AOUpdate");
            req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            if (datos != null) req.Content = new StringContent(JsonSerializer.Serialize(datos), Encoding.UTF8, "application/json");
            using var resp = await http.SendAsync(req, ct).ConfigureAwait(false);
            return (resp.StatusCode, await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false));
        }
        private static void Exigir(HttpStatusCode actual, HttpStatusCode esperado, string accion)
        {
            if (actual != esperado) throw new InvalidOperationException($"{accion}: HTTP {(int)actual}. Comprueba permisos, nombre y conexión antes de repetir.");
        }
        public async Task<string> UsuarioAsync(CancellationToken ct)
        {
            var r = await Enviar(HttpMethod.Get, "user", ct).ConfigureAwait(false);
            Exigir(r.Estado, HttpStatusCode.OK, "Autenticación GitHub");
            using var d = JsonDocument.Parse(r.Cuerpo);
            return ValidarPropietario(d.RootElement.GetProperty("login").GetString());
        }
        public async Task CrearAsync(string nombre, bool privado, CancellationToken ct)
        {
            ValidarNombre(nombre);
            var r = await Enviar(HttpMethod.Post, "user/repos", ct, new { name = nombre, @private = privado, auto_init = false }).ConfigureAwait(false);
            Exigir(r.Estado, HttpStatusCode.Created, "Creación remota");
        }
        private static bool ConflictoVacio(string cuerpo)
        {
            using var d = JsonDocument.Parse(cuerpo);
            return d.RootElement.TryGetProperty("message", out var m) && m.ValueKind == JsonValueKind.String && string.Equals(m.GetString(), "Git Repository is empty.", StringComparison.OrdinalIgnoreCase);
        }
        public async Task<string> VerificarVacioAsync(string propietario, string nombre, CancellationToken ct)
        {
            var url = Url(propietario, nombre);
            var ruta = $"repos/{propietario}/{nombre}";
            var r = await Enviar(HttpMethod.Get, ruta, ct).ConfigureAwait(false);
            Exigir(r.Estado, HttpStatusCode.OK, "Consulta del repositorio");
            using (var d = JsonDocument.Parse(r.Cuerpo))
            {
                var root = d.RootElement;
                if (!root.TryGetProperty("clone_url", out var clone) || !string.Equals(clone.GetString(), url, StringComparison.OrdinalIgnoreCase) ||
                    !root.TryGetProperty("permissions", out var permisos) || !permisos.TryGetProperty("push", out var push) || push.ValueKind != JsonValueKind.True ||
                    !root.TryGetProperty("archived", out var archivado) || archivado.ValueKind != JsonValueKind.False ||
                    !root.TryGetProperty("disabled", out var deshabilitado) || deshabilitado.ValueKind != JsonValueKind.False)
                    throw new InvalidOperationException("No se pudo verificar la identidad del remoto y el permiso de escritura, o el repositorio no está activo.");
            }
            var commits = await Enviar(HttpMethod.Get, ruta + "/commits?per_page=1", ct).ConfigureAwait(false);
            if (commits.Estado != HttpStatusCode.Conflict || !ConflictoVacio(commits.Cuerpo)) throw new InvalidOperationException("No se ha confirmado que el repositorio remoto esté vacío.");
            foreach (var tipo in new[] { "heads", "tags" })
            {
                var refs = await Enviar(HttpMethod.Get, ruta + "/git/matching-refs/" + tipo, ct).ConfigureAwait(false);
                if (refs.Estado == HttpStatusCode.Conflict && ConflictoVacio(refs.Cuerpo)) continue;
                if (refs.Estado != HttpStatusCode.OK) throw new InvalidOperationException("No se pudieron verificar las referencias remotas.");
                using var d = JsonDocument.Parse(refs.Cuerpo);
                if (d.RootElement.ValueKind != JsonValueKind.Array || d.RootElement.GetArrayLength() != 0) throw new InvalidOperationException("El remoto contiene referencias Git.");
            }
            return url;
        }
        public static async Task VerificarLocalAsync(string carpeta, CancellationToken ct)
        {
            var r = await ProyectoLocalGit.InspeccionarAsync(carpeta, ct).ConfigureAwait(false);
            if (r.Tipo != ProyectoLocalGit.Estado.Repositorio || !string.IsNullOrWhiteSpace(r.Remotos) || r.Rama == "HEAD separado" || string.IsNullOrWhiteSpace(r.Rama))
                throw new InvalidOperationException("Selecciona la raíz de un repositorio Git con rama activa y sin remotos configurados.");
        }
        public async Task ConectarAsync(string carpeta, string propietario, string nombre, CancellationToken ct)
        {
            await VerificarLocalAsync(carpeta, ct).ConfigureAwait(false);
            var url = await VerificarVacioAsync(propietario, nombre, ct).ConfigureAwait(false);
            await VerificarLocalAsync(carpeta, ct).ConfigureAwait(false);
            var r = await GitProcessRunner.RunAsync(carpeta, ct, "remote", "add", "origin", url).ConfigureAwait(false);
            if (r.ExitCode != 0) throw new InvalidOperationException("No se pudo conectar origin. Inspecciona el estado antes de repetir.");
            var comprobacion = await GitProcessRunner.RunAsync(carpeta, ct, "remote", "get-url", "origin").ConfigureAwait(false);
            if (comprobacion.ExitCode != 0 || comprobacion.Output.Trim() != url) throw new InvalidOperationException("No se pudo confirmar origin; comprueba el estado local antes de repetir.");
        }
    }
}
