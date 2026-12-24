using System;
using System.Linq;
using AOUpdate.Core;
using Xunit;

public class GitCommitFileSelectionTests
{
    [Fact] public void ArchivosConEspaciosYSinSeguimiento()
    {
        var lista = GitCommitFileSelection.Parsear(" M src/archivo con espacios.cs\0?? nuevo.zip\0");
        Assert.Equal(2, lista.Count);
        Assert.Equal("src/archivo con espacios.cs", lista[0].Ruta);
        Assert.Equal("nuevo.zip", lista[1].Ruta);
    }

    [Fact] public void RenombradosMantienenAmbasRutas()
    {
        var lista = GitCommitFileSelection.Parsear("R  nueva ruta.cs\0vieja ruta.cs\0");
        Assert.Equal(new[] { "nueva ruta.cs", "vieja ruta.cs" }, GitCommitFileSelection.RutasSeleccionadas(lista));
    }

    [Fact] public void SeleccionSoloIncluyeArchivosMarcados()
    {
        var lista = GitCommitFileSelection.Parsear(" M Core/a.cs\0?? paquete.zip\0");
        Assert.Equal(new[] { "Core/a.cs" }, GitCommitFileSelection.RutasSeleccionadas(lista.Take(1)));
    }

    [Fact] public void SoloLosArchivosSinSeguimientoSalenDesmarcados()
    {
        var lista = GitCommitFileSelection.Parsear(" M a.cs\0?? nuevo.zip\0A  preparado.cs\0 D b.cs\0");
        Assert.Equal(new[] { true, false, true, true }, lista.Select(x => x.MarcadoPorDefecto));
    }

    [Fact] public void SinArchivosDevuelveListaVacia() =>
        Assert.Empty(GitCommitFileSelection.Parsear(""));

    [Fact] public void FormatoInvalidoLanzaError() =>
        Assert.Throws<FormatException>(() => GitCommitFileSelection.Parsear("archivo.txt\0"));
}
