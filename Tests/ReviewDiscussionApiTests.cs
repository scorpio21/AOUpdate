using System;
using System.Net.Http;
using AOUpdate.Core;
using Xunit;

public class ReviewDiscussionApiTests
{
    [Fact] public void CreaUrlComentariosYRevisionesGitHub()
    {
        var urls = ReviewDiscussionApi.CrearUrls(false, "", "scorpio21/AOUpdate", 12);
        Assert.Equal(2, urls.Count);
        Assert.Contains("issues/12/comments", urls[0].AbsoluteUri);
        Assert.Contains("pulls/12/reviews", urls[1].AbsoluteUri);
    }
    [Fact] public void CreaUrlNotasGitLab()
    {
        var urls = ReviewDiscussionApi.CrearUrls(true, "https://gitlab.com", "grupo/proyecto", 3);
        Assert.Single(urls);
        Assert.Contains("grupo%2Fproyecto/merge_requests/3/notes", urls[0].AbsoluteUri);
    }
    [Fact] public void NoAdmiteNumeroInvalido() => Assert.Throws<ArgumentOutOfRangeException>(() =>
        ReviewDiscussionApi.CrearUrls(false, "", "a/b", 0));
    [Fact] public void RechazaRutaInvalida() => Assert.Throws<ArgumentException>(() =>
        ReviewDiscussionApi.CrearUrls(false, "", "../a", 1));
    [Fact] public void LeeComentarioGitHub()
    {
        var json = "[{\"body\":\"Hola\",\"user\":{\"login\":\"ana\"},\"created_at\":\"2026-11-18T10:00:00Z\"}]";
        var e = Assert.Single(ReviewDiscussionApi.Leer(json, false));
        Assert.Equal("ana", e.Autor);
        Assert.Equal("Hola", e.Texto);
        Assert.Equal("Comentario", e.Tipo);
        Assert.NotNull(e.Fecha);
    }
    [Fact] public void LeeRevisionGithub()
    {
        var json = "[{\"state\":\"APPROVED\",\"body\":\"Bien\",\"user\":{\"login\":\"maria\"}}]";
        var e = Assert.Single(ReviewDiscussionApi.Leer(json, false, true));
        Assert.Equal("Revisión", e.Tipo);
        Assert.Equal("APPROVED", e.Estado);
    }
    [Fact] public void LeeSolicitudDeCambios()
    {
        var json = "[{\"state\":\"CHANGES_REQUESTED\",\"body\":\"Cambiar\"}]";
        Assert.Equal("CHANGES_REQUESTED", Assert.Single(ReviewDiscussionApi.Leer(json, false, true)).Estado);
    }
    [Fact] public void IgnoraNotasSistemaGitLab()
    {
        var json = "[{\"system\":true,\"body\":\"cambió rama\"},{\"system\":false,\"body\":\"Revisado\",\"author\":{\"username\":\"carmelo\"}}]";
        var e = Assert.Single(ReviewDiscussionApi.Leer(json, true));
        Assert.Equal("carmelo", e.Autor);
    }
    [Fact] public void ListaVacia() => Assert.Empty(ReviewDiscussionApi.Leer("[]", false));
    [Fact] public void RechazaObjeto() => Assert.Throws<FormatException>(() => ReviewDiscussionApi.Leer("{}", false));
    [Fact] public void RechazaElementoInvalido() => Assert.Throws<FormatException>(() => ReviewDiscussionApi.Leer("[null]", false));
    [Fact] public void NormalizaEstadoDesconocido()
    {
        Assert.Equal("REVISIÓN", Assert.Single(ReviewDiscussionApi.Leer("[{\"state\":\"X\"}]", false, true)).Estado);
    }
    [Fact] public void LimitaTextoExtenso()
    {
        var texto = new string('a', 100100);
        var json = "[{\"body\":\"" + texto + "\"}]";
        Assert.True(Assert.Single(ReviewDiscussionApi.Leer(json, false)).Texto.Length <= 100002);
    }
}
