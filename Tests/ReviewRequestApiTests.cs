using System;
using AOUpdate.Core;
using Xunit;

public class ReviewRequestApiTests
{
    [Fact] public void UrlGitHub() => Assert.Equal("https://api.github.com/repos/usuario/repo/pulls?state=open&per_page=30&page=1",
        ReviewRequestApi.CrearUrl(false, "", "usuario/repo", true).ToString());
    [Fact] public void UrlGitLab() => Assert.Contains("projects/grupo%2Fsubgrupo%2Frepo/merge_requests?state=closed",
        ReviewRequestApi.CrearUrl(true, "https://gitlab.com", "grupo/subgrupo/repo", false).AbsoluteUri);
    [Theory]
    [InlineData("../otra")]
    [InlineData("solo")]
    [InlineData("usuario/repo?x=1")]
    [InlineData("usuario/repo/../../etc")]
    public void RutaInvalida(string ruta) => Assert.Throws<ArgumentException>(() => ReviewRequestApi.ValidarRuta(ruta));
    [Fact] public void GithubNoAdmiteSubgrupos() => Assert.Throws<ArgumentException>(() =>
        ReviewRequestApi.CrearUrl(false, "", "grupo/sub/repo", true));
    [Fact] public void PaginaFueraDeLimite() => Assert.Throws<ArgumentOutOfRangeException>(() =>
        ReviewRequestApi.CrearUrl(false, "", "user/repo", true, 6));
    [Fact] public void LeeGithub()
    {
        var j = "[{\"number\":12,\"title\":\"Arreglar\",\"html_url\":\"https://github.com/user/repo/pull/12\",\"state\":\"open\",\"draft\":true,\"user\":{\"login\":\"autor\"},\"head\":{\"ref\":\"feat\"},\"base\":{\"ref\":\"main\"}}]";
        var r = Assert.Single(ReviewRequestApi.Leer(j, false));
        Assert.Equal(12, r.Numero); Assert.Equal("autor", r.Autor); Assert.True(r.Borrador);
        Assert.Equal("feat", r.RamaOrigen);
    }
    [Fact] public void LeeGitLab()
    {
        var j = "[{\"iid\":8,\"title\":\"Cambio\",\"web_url\":\"https://gitlab.com/g/r/-/merge_requests/8\",\"state\":\"opened\",\"source_branch\":\"feature\",\"target_branch\":\"main\",\"author\":{\"username\":\"ana\"}}]";
        var r = Assert.Single(ReviewRequestApi.Leer(j, true));
        Assert.Equal("ana", r.Autor); Assert.Equal("main", r.RamaDestino);
    }
    [Fact] public void RechazaUrlInsegura() => Assert.Throws<FormatException>(() => ReviewRequestApi.Leer(
        "[{\"number\":1,\"title\":\"Test\",\"html_url\":\"http://example.com/pull/1\"}]", false));
    [Fact] public void RechazaObjeto() => Assert.Throws<FormatException>(() => ReviewRequestApi.Leer("{}", false));
    [Fact] public void RechazaSinTitulo() => Assert.Throws<FormatException>(() => ReviewRequestApi.Leer(
        "[{\"number\":1,\"html_url\":\"https://github.com/a/b/pull/1\"}]", false));
    [Fact] public void RechazaNumeroInvalido() => Assert.Throws<FormatException>(() => ReviewRequestApi.Leer(
        "[{\"number\":0,\"title\":\"ok\",\"html_url\":\"https://github.com/a/b/pull/1\"}]", false));
    [Fact] public void RechazaUrlGitHubAjena() => Assert.False(ReviewRequestApi.UrlSegura("https://example.com/aaa", false));
    [Fact] public void PermiteVacio() => Assert.Empty(ReviewRequestApi.Leer("[]", true));
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Error404SinTokenSugiereAutenticacionSinAfirmarPrivacidad(bool gitlab)
    {
        var mensaje = ReviewRequestApi.MensajeErrorHttp(System.Net.HttpStatusCode.NotFound, gitlab, false);
        Assert.Contains("404", mensaje);
        Assert.Contains("Si es privado", mensaje);
        Assert.Contains(gitlab ? "read_api" : "Pull requests: Read", mensaje);
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Error404ConTokenIndicaPermisosORuta(bool gitlab)
    {
        var mensaje = ReviewRequestApi.MensajeErrorHttp(System.Net.HttpStatusCode.NotFound, gitlab, true);
        Assert.Contains("404", mensaje);
        Assert.Contains("ruta", mensaje);
        Assert.DoesNotContain("introduce un token", mensaje);
    }
    [Fact] public void Error401IndicaTokenInvalido() =>
        Assert.Contains("token es válido", ReviewRequestApi.MensajeErrorHttp(System.Net.HttpStatusCode.Unauthorized, false, true));
    [Fact] public void Error403IndicaPermisosYLimites() =>
        Assert.Contains("límites", ReviewRequestApi.MensajeErrorHttp(System.Net.HttpStatusCode.Forbidden, false, true));
    [Fact] public void Error500Generico() =>
        Assert.Contains("500", ReviewRequestApi.MensajeErrorHttp(System.Net.HttpStatusCode.InternalServerError, false, false));
}
