using AOUpdate.Core;
using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

public class ReviewHttpErrorTests
{
    [Fact] public void MuestraError422GitHub()
    {
        var mensaje = ReviewHttpError.Formatear(HttpStatusCode.UnprocessableEntity, false,
            "{\"message\":\"You cannot request changes on your own pull request\"}");
        Assert.Contains("422", mensaje);
        Assert.Contains("You cannot request changes", mensaje);
    }
    [Fact] public void OcultaTokenSiApareceEnMensaje()
    {
        var mensaje = ReviewHttpError.Formatear(HttpStatusCode.Forbidden, false,
            "{\"message\":\"Invalid abc-secret-xyz\"}", "abc-secret-xyz");
        Assert.DoesNotContain("abc-secret-xyz", mensaje);
        Assert.Contains("[token oculto]", mensaje);
    }
    [Fact] public void NoMuestraJsonCrudo()
    {
        var mensaje = ReviewHttpError.Formatear(HttpStatusCode.BadRequest, true,
            "{\"password\":\"secreto\",\"other\":1}");
        Assert.DoesNotContain("secreto", mensaje);
        Assert.Contains("400", mensaje);
    }
    [Fact] public void RespuestaHtmlUsaMensajeGenerico()
    {
        var mensaje = ReviewHttpError.Formatear(HttpStatusCode.InternalServerError, false,
            "<html>datos privados</html>");
        Assert.DoesNotContain("datos privados", mensaje);
    }
    [Fact] public void LimitaTextoLargo()
    {
        var mensaje = ReviewHttpError.Formatear(HttpStatusCode.UnprocessableEntity, false,
            "{\"message\":\"" + new string('x', 5000) + "\"}");
        Assert.True(mensaje.Length < 400);
    }
    [Fact] public async Task LeeErrorDeRespuestaHttp()
    {
        using var respuesta = new HttpResponseMessage(HttpStatusCode.UnprocessableEntity) {
            Content = new StringContent("{\"message\":\"Review rejected\"}", Encoding.UTF8, "application/json") };
        var mensaje = await ReviewHttpError.DesdeRespuestaAsync(respuesta, false, "", CancellationToken.None);
        Assert.Contains("Review rejected", mensaje);
    }
}
