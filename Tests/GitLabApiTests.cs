using System;
using System.Text.Json;
using AOUpdate.Core;
using Xunit;

public class GitLabApiTests
{
    [Fact] public void ApiBaseGitLabCom() => Assert.Equal("https://gitlab.com/api/v4/", GitLabApi.ApiBase("https://gitlab.com").ToString());
    [Fact] public void ApiBaseServidorPropio() => Assert.Equal("https://gitlab.example.org:8443/api/v4/", GitLabApi.ApiBase("https://gitlab.example.org:8443/").ToString());
    [Theory]
    [InlineData("http://gitlab.com")]
    [InlineData("https://user:secret@gitlab.com")]
    [InlineData("https://gitlab.com/foo")]
    [InlineData("https://gitlab.com?x=1")]
    [InlineData("no es url")]
    public void UrlInvalida(string url) => Assert.Throws<ArgumentException>(() => GitLabApi.ApiBase(url));
    [Fact] public void PayloadPrivado()
    {
        using var doc = JsonDocument.Parse(GitLabApi.CrearPayload(" Pruebas ", true));
        Assert.Equal("Pruebas", doc.RootElement.GetProperty("name").GetString());
        Assert.Equal("private", doc.RootElement.GetProperty("visibility").GetString());
    }
    [Fact] public void PayloadPublico() => Assert.Contains("\"public\"", GitLabApi.CrearPayload("Prueba", false));
    [Fact] public void NombreVacio() => Assert.Throws<ArgumentException>(() => GitLabApi.CrearPayload(" ", true));
    [Fact] public void ListaDeProyectos()
    {
        const string json = "[{\"name\":\"Demo\",\"path_with_namespace\":\"user/demo\",\"web_url\":\"https://gitlab.com/user/demo\",\"http_url_to_repo\":\"https://gitlab.com/user/demo.git\",\"visibility\":\"private\"}]";
        var p = Assert.Single(GitLabApi.LeerProyectos(json));
        Assert.Equal("user/demo", p.Ruta);
        Assert.EndsWith("demo.git", p.UrlGit);
    }
    [Fact] public void RespuestaInvalida() => Assert.Throws<FormatException>(() => GitLabApi.LeerProyectos("{}"));
    [Fact] public void ProyectoSinWeb() => Assert.Throws<FormatException>(() => GitLabApi.LeerProyecto("{\"name\":\"x\",\"path_with_namespace\":\"a/x\"}"));
}
