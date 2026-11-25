using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AOUpdate.Core;
using Xunit;

public class RemotoProyectoGitHubTests
{
    private const string Meta = "{\"clone_url\":\"https://github.com/usuario/proyecto.git\",\"permissions\":{\"push\":true},\"archived\":false,\"disabled\":false}";
    private const string Vacio = "{\"message\":\"Git Repository is empty.\"}";
    private sealed class Api : HttpMessageHandler
    {
        public readonly Queue<(HttpStatusCode, string)> Respuestas = new();
        public readonly List<(string Metodo, string Ruta, string Cuerpo)> Llamadas = new();
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            Assert.Equal("api.github.com", request.RequestUri!.Host);
            Assert.Equal("Bearer", request.Headers.Authorization!.Scheme);
            Llamadas.Add((request.Method.Method, request.RequestUri.PathAndQuery, request.Content == null ? "" : await request.Content.ReadAsStringAsync(token)));
            var (estado, cuerpo) = Respuestas.Dequeue();
            return new HttpResponseMessage(estado) { Content = new StringContent(cuerpo) };
        }
        public void Agregar(HttpStatusCode estado, string cuerpo) => Respuestas.Enqueue((estado, cuerpo));
    }
    [Fact] public void UrlNoIncluyeToken() => Assert.Equal("https://github.com/usuario/proyecto.git", RemotoProyectoGitHub.Url("usuario", "proyecto"));
    [Fact] public void RechazaNombreConRuta() => Assert.Throws<ArgumentException>(() => RemotoProyectoGitHub.Url("usuario", "../otro"));
    [Fact] public async Task AutenticacionIdentificaCuenta()
    {
        var api = new Api(); api.Agregar(HttpStatusCode.OK, "{\"login\":\"usuario\"}");
        using var http = new HttpClient(api);
        Assert.Equal("usuario", await new RemotoProyectoGitHub(http, "prueba").UsuarioAsync(default));
    }
    [Fact] public async Task CreacionPrivadaSinInicializar()
    {
        var api = new Api(); api.Agregar(HttpStatusCode.Created, "{}");
        using var http = new HttpClient(api);
        await new RemotoProyectoGitHub(http, "prueba").CrearAsync("proyecto", true, default);
        var llamada = Assert.Single(api.Llamadas);
        Assert.Equal("POST", llamada.Metodo); Assert.Equal("/user/repos", llamada.Ruta);
        Assert.Contains("\"private\":true", llamada.Cuerpo); Assert.Contains("\"auto_init\":false", llamada.Cuerpo);
    }
    [Fact] public async Task ErrorCreacionNoSeReintenta()
    {
        var api = new Api(); api.Agregar(HttpStatusCode.ServiceUnavailable, "{}");
        using var http = new HttpClient(api);
        await Assert.ThrowsAsync<InvalidOperationException>(() => new RemotoProyectoGitHub(http, "prueba").CrearAsync("proyecto", false, default));
        Assert.Single(api.Llamadas);
    }
    [Fact] public async Task AceptaRemotoVacioVerificado()
    {
        var api = new Api(); api.Agregar(HttpStatusCode.OK, Meta); api.Agregar(HttpStatusCode.Conflict, Vacio); api.Agregar(HttpStatusCode.OK, "[]"); api.Agregar(HttpStatusCode.Conflict, Vacio);
        using var http = new HttpClient(api);
        Assert.Equal(RemotoProyectoGitHub.Url("usuario", "proyecto"), await new RemotoProyectoGitHub(http, "prueba").VerificarVacioAsync("usuario", "proyecto", default));
        Assert.Equal(4, api.Llamadas.Count);
    }
    [Fact] public async Task RechazaRemotoConCommits()
    {
        var api = new Api(); api.Agregar(HttpStatusCode.OK, Meta); api.Agregar(HttpStatusCode.OK, "[{}]");
        using var http = new HttpClient(api);
        await Assert.ThrowsAsync<InvalidOperationException>(() => new RemotoProyectoGitHub(http, "prueba").VerificarVacioAsync("usuario", "proyecto", default));
    }
    [Fact] public async Task RechazaSinPermisoPush()
    {
        var api = new Api(); api.Agregar(HttpStatusCode.OK, Meta.Replace("\"push\":true", "\"push\":false"));
        using var http = new HttpClient(api);
        await Assert.ThrowsAsync<InvalidOperationException>(() => new RemotoProyectoGitHub(http, "prueba").VerificarVacioAsync("usuario", "proyecto", default));
        Assert.Single(api.Llamadas);
    }
    [Fact] public async Task RechazaReferenciasExistentes()
    {
        var api = new Api(); api.Agregar(HttpStatusCode.OK, Meta); api.Agregar(HttpStatusCode.Conflict, Vacio); api.Agregar(HttpStatusCode.OK, "[{}]");
        using var http = new HttpClient(api);
        await Assert.ThrowsAsync<InvalidOperationException>(() => new RemotoProyectoGitHub(http, "prueba").VerificarVacioAsync("usuario", "proyecto", default));
    }
    [Fact] public async Task CancelacionNoEnviaPeticion()
    {
        var api = new Api(); using var http = new HttpClient(api); using var fuente = new CancellationTokenSource(); fuente.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => new RemotoProyectoGitHub(http, "prueba").CrearAsync("proyecto", true, fuente.Token));
        Assert.Empty(api.Llamadas);
    }
}
