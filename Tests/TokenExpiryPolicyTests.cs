#nullable enable
using System;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AOUpdate.Core;
using Xunit;

public class TokenExpiryPolicyTests
{
    private static HttpResponseMessage Respuesta(HttpStatusCode estado, string? cabecera)
    {
        var respuesta = new HttpResponseMessage(estado);
        if (cabecera != null)
            respuesta.Headers.TryAddWithoutValidation("GitHub-Authentication-Token-Expiration", cabecera);
        return respuesta;
    }

    [Fact] public void ExtraeFechaSinLeerElToken()
    {
        using var respuesta = Respuesta(HttpStatusCode.OK, "2026-12-01T00:00:00Z");
        Assert.Equal(new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero),
            TokenExpiryPolicy.LeerGitHub(respuesta, true));
    }

    [Fact] public void OmiteCabeceraSiNoHayToken()
    {
        using var respuesta = Respuesta(HttpStatusCode.OK, "2026-12-01T00:00:00Z");
        Assert.Null(TokenExpiryPolicy.LeerGitHub(respuesta, false));
    }

    [Fact] public void OmiteRespuestaRechazada()
    {
        using var respuesta = Respuesta(HttpStatusCode.Unauthorized, "2026-12-01T00:00:00Z");
        Assert.Null(TokenExpiryPolicy.LeerGitHub(respuesta, true));
    }

    [Fact] public void OmiteCabeceraNoValida()
    {
        using var respuesta = Respuesta(HttpStatusCode.OK, "no-es-fecha");
        Assert.Null(TokenExpiryPolicy.LeerGitHub(respuesta, true));
    }

    [Fact] public void NoAvisaSiFaltanMasDeCatorceDias()
    {
        var ahora = new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero);
        Assert.Null(TokenExpiryPolicy.Aviso(ahora.AddDays(15), ahora));
    }

    [Fact] public void AvisaAlLlegarAlUmbral()
    {
        var ahora = new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero);
        Assert.Contains("14 días", TokenExpiryPolicy.Aviso(ahora.AddDays(14), ahora));
    }

    [Fact] public void AvisaCuandoVenceHoy()
    {
        var ahora = new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero);
        Assert.Contains("hoy", TokenExpiryPolicy.Aviso(ahora, ahora));
    }

    [Fact] public void AvisaCuandoYaHaVencido()
    {
        var ahora = new DateTimeOffset(2026, 11, 2, 0, 0, 0, TimeSpan.Zero);
        Assert.Contains("venció", TokenExpiryPolicy.Aviso(ahora.AddDays(-1), ahora));
    }

    [Fact] public void SinFechaNoAvisa() => Assert.Null(TokenExpiryPolicy.Aviso(null, DateTimeOffset.UtcNow));

    [Fact] public void FechaDeCabeceraAusenteNoAvisa()
    {
        using var respuesta = Respuesta(HttpStatusCode.OK, null);
        Assert.Null(TokenExpiryPolicy.LeerGitHub(respuesta, true));
    }

    [Fact] public void NoAdmiteUmbralesInvalidos()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => TokenExpiryPolicy.Aviso(DateTimeOffset.UtcNow, DateTimeOffset.UtcNow, -1));
    }
    private sealed class RespuestaSimulada : HttpMessageHandler
    {
        private readonly HttpStatusCode estado;
        private readonly string? vencimiento;
        public RespuestaSimulada(HttpStatusCode estado, string? vencimiento)
        {
            this.estado = estado;
            this.vencimiento = vencimiento;
        }
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var respuesta = new HttpResponseMessage(estado)
            {
                Content = new StringContent("[]")
            };
            if (vencimiento != null)
                respuesta.Headers.TryAddWithoutValidation("GitHub-Authentication-Token-Expiration", vencimiento);
            return Task.FromResult(respuesta);
        }
    }

    [Fact] public async Task ConsultaGitHubComunicaCaducidadSinPeticionesExtra()
    {
        using var http = new HttpClient(new RespuestaSimulada(HttpStatusCode.OK, "2026-12-01T00:00:00Z"));
        DateTimeOffset? recibida = null;
        var lista = await ReviewRequestApi.ListarAsync(http, false, "", "usuario/repo", "token",
            true, CancellationToken.None, fecha => recibida = fecha);
        Assert.Empty(lista);
        Assert.Equal(new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero), recibida);
    }

    [Fact] public async Task ConsultaGitHubSinTokenNoComunicaFecha()
    {
        using var http = new HttpClient(new RespuestaSimulada(HttpStatusCode.OK, "2026-12-01T00:00:00Z"));
        bool invocada = false;
        await ReviewRequestApi.ListarAsync(http, false, "", "usuario/repo", "", true,
            CancellationToken.None, _ => invocada = true);
        Assert.False(invocada);
    }

    [Fact] public async Task ConsultaGitLabNoInterpretaCabeceraGitHub()
    {
        using var http = new HttpClient(new RespuestaSimulada(HttpStatusCode.OK, "2026-12-01T00:00:00Z"));
        bool invocada = false;
        await ReviewRequestApi.ListarAsync(http, true, "https://gitlab.com", "grupo/proyecto", "token",
            true, CancellationToken.None, _ => invocada = true);
        Assert.False(invocada);
    }

    [Fact] public async Task RespuestaRechazadaNoComunicaCaducidad()
    {
        using var http = new HttpClient(new RespuestaSimulada(HttpStatusCode.Unauthorized, "2026-12-01T00:00:00Z"));
        bool invocada = false;
        await Assert.ThrowsAsync<HttpRequestException>(() => ReviewRequestApi.ListarAsync(http, false,
            "", "usuario/repo", "token", true, CancellationToken.None, _ => invocada = true));
        Assert.False(invocada);
    }

}
