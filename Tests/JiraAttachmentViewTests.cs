using AOUpdate.Core;
using System;
using System.Linq;
using Xunit;

namespace AOUpdate.Tests;

public class JiraAttachmentViewTests
{
    private static readonly JiraIssueAttachments.Adjunto[] Archivos =
    {
        new(15, "zeta.PNG", 3000, "Carmelo"),
        new(12, "alpha.txt", 200, "María"),
        new(18, "Beta.pdf", 3000, "Carmelo"),
        new(19, "ALPHA.TXT", 100, "Pedro")
    };

    [Fact] public void BusquedaPorNombre_SinDistinguirMayusculas() =>
        Assert.Equal(2, JiraAttachmentView.FiltrarOrdenar(Archivos, "ALPHA", JiraAttachmentView.Orden.NombreAscendente).Count);

    [Fact] public void BusquedaPorAutor() =>
        Assert.Equal(new long[] { 18, 15 }, JiraAttachmentView.FiltrarOrdenar(Archivos, "carmelo", JiraAttachmentView.Orden.NombreAscendente).Select(a => a.Id));

    [Fact] public void BuscaIgnorandoEspacios() =>
        Assert.Single(JiraAttachmentView.FiltrarOrdenar(Archivos, "  beta  ", JiraAttachmentView.Orden.NombreAscendente));

    [Fact] public void BusquedaSinCoincidencias() =>
        Assert.Empty(JiraAttachmentView.FiltrarOrdenar(Archivos, "nada", JiraAttachmentView.Orden.NombreAscendente));

    [Fact] public void BusquedaVacia_MuestraTodos() =>
        Assert.Equal(4, JiraAttachmentView.FiltrarOrdenar(Archivos, "", JiraAttachmentView.Orden.NombreAscendente).Count);

    [Fact] public void OrdenaNombreDescendente() =>
        Assert.Equal(new long[] { 15, 18, 12, 19 }, JiraAttachmentView.FiltrarOrdenar(Archivos, "", JiraAttachmentView.Orden.NombreDescendente).Select(a => a.Id));

    [Fact] public void OrdenaTamanoAscendente() =>
        Assert.Equal(new long[] { 19, 12, 18, 15 }, JiraAttachmentView.FiltrarOrdenar(Archivos, "", JiraAttachmentView.Orden.TamanoAscendente).Select(a => a.Id));

    [Fact] public void OrdenaTamanoDescendente() =>
        Assert.Equal(new long[] { 18, 15, 12, 19 }, JiraAttachmentView.FiltrarOrdenar(Archivos, "", JiraAttachmentView.Orden.TamanoDescendente).Select(a => a.Id));

    [Fact] public void TamanoTotal_NoDependeDelFiltro() =>
        Assert.Equal(6300, JiraAttachmentView.TamanoTotal(Archivos));

    [Fact] public void NoModificaColeccionOriginal()
    {
        _ = JiraAttachmentView.FiltrarOrdenar(Archivos, "", JiraAttachmentView.Orden.NombreAscendente);
        Assert.Equal(new long[] { 15, 12, 18, 19 }, Archivos.Select(a => a.Id));
    }

    [Fact] public void RechazaOrdenInvalido() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => JiraAttachmentView.FiltrarOrdenar(Archivos, "", (JiraAttachmentView.Orden)99));
}
