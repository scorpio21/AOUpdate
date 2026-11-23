using System.Net;
using System.Net.Http;
using AOUpdate.Core;
using Xunit;

public class TokenAuthDiagnosticTests
{
    [Theory]
    [InlineData(HttpStatusCode.Unauthorized, TokenAuthDiagnostic.Problema.CredencialRechazada)]
    [InlineData(HttpStatusCode.Forbidden, TokenAuthDiagnostic.Problema.AccesoDenegado)]
    [InlineData(HttpStatusCode.NotFound, TokenAuthDiagnostic.Problema.Ninguno)]
    [InlineData(HttpStatusCode.TooManyRequests, TokenAuthDiagnostic.Problema.Ninguno)]
    [InlineData(HttpStatusCode.OK, TokenAuthDiagnostic.Problema.Ninguno)]
    public void ClasificaEstadoReal(HttpStatusCode estado, TokenAuthDiagnostic.Problema esperado)
    {
        Assert.Equal(esperado, TokenAuthDiagnostic.Clasificar(estado, true));
    }

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized)]
    [InlineData(HttpStatusCode.Forbidden)]
    public void SinTokenNoAconsejaRenovacion(HttpStatusCode estado)
    {
        Assert.Equal(TokenAuthDiagnostic.Problema.Ninguno, TokenAuthDiagnostic.Clasificar(estado, false));
    }

    [Fact]
    public void IgnoraTextoQuePareceUnErrorDeAutenticacion()
    {
        var error = new HttpRequestException("Token caducado (401) sin estado HTTP confirmado");
        Assert.Equal(TokenAuthDiagnostic.Problema.Ninguno, TokenAuthDiagnostic.Clasificar(error, true));
    }

    [Fact]
    public void UtilizaEstadoHTTPEnExcepcion()
    {
        var error = new HttpRequestException("rechazado", null, HttpStatusCode.Unauthorized);
        Assert.Equal(TokenAuthDiagnostic.Problema.CredencialRechazada, TokenAuthDiagnostic.Clasificar(error, true));
    }

    [Fact]
    public void MensajeDe401NoDaPorConfirmadaCaducidad()
    {
        var mensaje = TokenAuthDiagnostic.Mensaje(TokenAuthDiagnostic.Problema.CredencialRechazada, "GitHub");
        Assert.Contains("Puede ser", mensaje);
        Assert.Contains("401", mensaje);
    }

    [Fact]
    public void MensajeDe403NoConfundePermisosConCaducidad()
    {
        var mensaje = TokenAuthDiagnostic.Mensaje(TokenAuthDiagnostic.Problema.AccesoDenegado, "Jira Cloud");
        Assert.Contains("permisos", mensaje);
        Assert.Contains("403", mensaje);
    }
}
