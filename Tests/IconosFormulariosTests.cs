using System.Buffers.Binary;
using System.Xml.Linq;
using Xunit;

namespace AOUpdate.Tests;

public class IconosFormulariosTests
{
    [Theory]
    [InlineData("Plugins", "Complementos")]
    [InlineData("EditorTema", "EditorTema")]
    [InlineData("Actualizacion", "Actualizaciones")]
    [InlineData("Diff", "Diferencias")]
    [InlineData("Stash", "Stash")]
    [InlineData("Tags", "Tags")]
    [InlineData("Estadisticas", "Estadisticas")]
    [InlineData("ResolverConflictos", "Conflictos")]
    [InlineData("GitLab", "GitLab")]
    [InlineData("SolicitudesRevision", "SolicitudesRevision")]
    [InlineData("ConsolaFlotante", "Consola")]
    [InlineData("DetalleRevision", "DetalleRevision")]
    [InlineData("ErrorGit", "ErrorGit")]
    [InlineData("PublicarRevision", "PublicarRevision")]
    [InlineData("SelectorRama", "SelectorRama")]
    [InlineData("VistaPreviaCorreccion", "VistaPreviaCorreccion")]
    [InlineData("GraficoCommits", "GraficoCommits")]
    [InlineData("Configuracion", "Configuracion")]
    [InlineData("BitbucketConfiguracion", "Bitbucket")]
    [InlineData("AnalizadorCodigo", "AnalizadorCodigo")]
    [InlineData("VisorCodigo", "VisorCodigo")]
    [InlineData("GestorIconos", "GestorIconos")]
    [InlineData("AcercaDe", "AcercaDe")]
    public void IconoDelDisenadorCoincideConCatalogoYEsMultirresolucion(string formulario, string recurso)
    {
        var directorio = Path.Combine(AppContext.BaseDirectory, "IconFixtures");
        byte[] catalogo = Leer(Path.Combine(directorio, "Resources.xml"), "Icono" + recurso + "Ventana");
        byte[] asignado = Leer(Path.Combine(directorio, "Forms", "Frm" + formulario + ".xml"), "$this.Icon");
        Assert.Equal(catalogo, asignado);
        Assert.Equal(0, BinaryPrimitives.ReadUInt16LittleEndian(catalogo.AsSpan(0, 2)));
        Assert.Equal(1, BinaryPrimitives.ReadUInt16LittleEndian(catalogo.AsSpan(2, 2)));
        int entradas = BinaryPrimitives.ReadUInt16LittleEndian(catalogo.AsSpan(4, 2));
        Assert.True(entradas >= 6);
        Assert.True(catalogo.Length >= 6 + entradas * 16);
        var medidas = new HashSet<int>();
        for (int i = 0; i < entradas; i++)
        {
            int inicio = 6 + i * 16;
            int ancho = catalogo[inicio] == 0 ? 256 : catalogo[inicio];
            int alto = catalogo[inicio + 1] == 0 ? 256 : catalogo[inicio + 1];
            Assert.Equal(ancho, alto);
            medidas.Add(ancho);
            uint longitud = BinaryPrimitives.ReadUInt32LittleEndian(catalogo.AsSpan(inicio + 8, 4));
            uint offset = BinaryPrimitives.ReadUInt32LittleEndian(catalogo.AsSpan(inicio + 12, 4));
            Assert.True(longitud > 0 && offset >= 6 + entradas * 16 && (ulong)offset + longitud <= (ulong)catalogo.Length);
        }
        foreach (int medida in new[] {16, 24, 32, 48, 64, 256}) Assert.Contains(medida, medidas);
    }

    private static byte[] Leer(string archivo, string clave)
    {
        var recurso = XDocument.Load(archivo).Root!.Elements("data").Single(x => (string?)x.Attribute("name") == clave);
        return Convert.FromBase64String(recurso.Element("value")!.Value);
    }
}
