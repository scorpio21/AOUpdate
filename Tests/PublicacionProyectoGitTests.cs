using System;
using AOUpdate.Core;
using Xunit;

public class PublicacionProyectoGitTests
{
    [Fact] public void SinGitSoloInicializa()
    {
        var p = PublicacionProyectoGit.Pasos(ProyectoLocalGit.Estado.SinGit, false, false, false, true, false, false);
        Assert.True(p.Inicializar); Assert.False(p.Gitignore || p.PrimerCommit || p.Remoto || p.Publicar);
    }
    [Fact] public void GitSinIgnore()
    {
        var p = PublicacionProyectoGit.Pasos(ProyectoLocalGit.Estado.Repositorio, true, false, false, true, false, false);
        Assert.True(p.Gitignore); Assert.False(p.PrimerCommit || p.Publicar);
    }
    [Fact] public void GitConIgnoreSinCommit()
    {
        var p = PublicacionProyectoGit.Pasos(ProyectoLocalGit.Estado.Repositorio, true, true, false, false, true, false);
        Assert.True(p.PrimerCommit); Assert.False(p.Remoto || p.Publicar);
    }
    [Fact] public void CommitSinRemoto()
    {
        var p = PublicacionProyectoGit.Pasos(ProyectoLocalGit.Estado.Repositorio, true, true, true, true, false, false);
        Assert.True(p.Remoto); Assert.False(p.PrimerCommit || p.Publicar);
    }
    [Fact] public void RecuperaProyectoListo()
    {
        var p = PublicacionProyectoGit.Pasos(ProyectoLocalGit.Estado.Repositorio, true, true, true, false, true, false);
        Assert.True(p.Publicar); Assert.False(p.Inicializar || p.PrimerCommit || p.Remoto);
    }
    [Fact] public void PublicadoNoRepitePush() => Assert.False(PublicacionProyectoGit.Pasos(ProyectoLocalGit.Estado.Repositorio, true, true, true, false, true, true).Publicar);
    [Fact] public void CabezaSeparadaBloquea() => Assert.False(PublicacionProyectoGit.Pasos(ProyectoLocalGit.Estado.Repositorio, false, true, true, false, true, false).Publicar);
    [Theory]
    [InlineData("https://github.com/scorpio21/proyecto.git", true)]
    [InlineData("https://token@github.com/scorpio21/proyecto.git", false)]
    [InlineData("https://github.com.ejemplo.org/scorpio21/proyecto.git", false)]
    [InlineData("https://github.com/a/b.git\nhttps://github.com/a/c.git", false)]
    public void ValidaUrl(string url, bool esperada) => Assert.Equal(esperada, PublicacionProyectoGit.EsUrlGitHub(url));
    [Fact] public void RemotoConReferenciasSeRechaza()
    {
        PublicacionProyectoGit.ExigirVacio("");
        Assert.Throws<InvalidOperationException>(() => PublicacionProyectoGit.ExigirVacio("abc\trefs/tags/v1"));
    }
    [Fact] public void PushSoloCommitConfirmadoSinFuerza()
    {
        var plan = new PublicacionProyectoGit.Plan("carpeta", "main", "abc", "https://github.com/a/b.git");
        Assert.Equal(new[] { "push", "--no-force", "--no-follow-tags", "--recurse-submodules=no", "origin", "abc:refs/heads/main" }, PublicacionProyectoGit.ArgumentosPush(plan));
    }
    [Fact] public void VerificaCommitYRama()
    {
        Assert.True(PublicacionProyectoGit.Coincide("abc\trefs/heads/main\r\n", "main", "abc"));
        Assert.False(PublicacionProyectoGit.Coincide("abc\trefs/heads/otra\n", "main", "abc"));
        Assert.False(PublicacionProyectoGit.Coincide("def\trefs/heads/main\n", "main", "abc"));
    }
}
