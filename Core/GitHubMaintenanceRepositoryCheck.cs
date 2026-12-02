#nullable enable
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace AOUpdate.Core
{
    public static class GitHubMaintenanceRepositoryCheck
    {
        public sealed record Resultado(string Area, bool LecturaCorrecta, string Diagnostico, string PermisoEscritura);

        public static string NormalizarRepositorio(string repositorio)
        {
            string valor = repositorio.Trim();
            if (!Regex.IsMatch(valor, @"\A[A-Za-z0-9][A-Za-z0-9-]{0,38}/[A-Za-z0-9_.-]{1,100}\z", RegexOptions.CultureInvariant) ||
                valor.EndsWith("/.", StringComparison.Ordinal) || valor.EndsWith("/..", StringComparison.Ordinal))
                throw new ArgumentException("Introduce propietario/repositorio de GitHub.");
            return valor;
        }

        public static async Task<IReadOnlyList<Resultado>> ConsultarAsync(HttpClient cliente, string token, string repositorio, CancellationToken cancelacion = default)
        {
            string ruta = NormalizarRepositorio(repositorio);
            string credencial = GitHubMaintenanceCredentialStore.Validar(token);
            var resultados = new List<Resultado>();
            foreach (var (area, endpoint, operacion) in new[] {
                ("Actions", "actions/runs", GitHubMaintenancePolicy.Operacion.BorrarEjecucion),
                ("Releases", "releases", GitHubMaintenancePolicy.Operacion.BorrarRelease),
                ("Tags", "tags", GitHubMaintenancePolicy.Operacion.BorrarTag) })
            {
                cancelacion.ThrowIfCancellationRequested();
                using var solicitud = new HttpRequestMessage(HttpMethod.Get, $"https://api.github.com/repos/{ruta}/{endpoint}?per_page=1");
                solicitud.Headers.Authorization = new AuthenticationHeaderValue("Bearer", credencial);
                solicitud.Headers.UserAgent.ParseAdd("AOUpdate/1.0.10");
                solicitud.Headers.Accept.ParseAdd("application/vnd.github+json");
                var requisito = GitHubMaintenancePolicy.Obtener(operacion);
                using var respuesta = await cliente.SendAsync(solicitud, HttpCompletionOption.ResponseHeadersRead, cancelacion).ConfigureAwait(false);
                bool correcta = respuesta.IsSuccessStatusCode;
                resultados.Add(new Resultado(area, correcta,
                    correcta ? "Consulta de lectura correcta." : GitHubMaintenancePolicy.Diagnosticar(respuesta.StatusCode),
                    $"No verificado; fine-grained requiere {requisito.Permiso} {requisito.Nivel}."));
            }
            return resultados;
        }
    }
}
