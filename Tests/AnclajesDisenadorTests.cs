using Xunit;

namespace AOUpdate.Tests;

// Issue #56: en FrmDetalleJira los cuadros de Resumen y Descripción medían 1400 px dentro de una
// tarjeta de 966. Un control anclado a la derecha guarda su margen respecto al tamaño que tiene el
// contenedor cuando se calcula el anclaje; si el contenedor no tiene Size (200 x 100 por defecto)
// y el control mide más, el margen sale negativo y al abrir la ventana se estira hasta salirse.
public class AnclajesDisenadorTests
{
    private const int TamanoPorDefecto = 200;
    // Las tablas y los flujos colocan a sus hijos ellos mismos (Location no cuenta), por eso no se juzgan.
    private static readonly string[] Contenedores = { "Panel", "GroupBox" };

    private static IEnumerable<string> Formularios() =>
        Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures"), "*.Designer.txt")
            .Select(a => Path.GetFileName(a)[..^".Designer.txt".Length]).OrderBy(n => n);

    // Controles anclados a la derecha cuyo borde derecho supera el ancho que tiene su contenedor al anclar.
    internal static IEnumerable<string> Desbordes(Disenador d)
    {
        foreach (var c in d.Controles)
        {
            if (c.Padre is not { Length: > 0 } padre || !d.Existe(padre)) continue;
            if (c.Propiedad("Anchor") is not { } anclaje || !anclaje.Contains("AnchorStyles.Right")) continue;
            var posicion = c.Numeros("Location");
            var tamano = c.Numeros("Size");
            if (posicion.Length != 2 || tamano.Length != 2) continue;

            var contenedor = d.Control(padre);
            var ancho = contenedor.Numeros("Size");
            int anchoContenedor = ancho.Length == 2 ? ancho[0]
                : Contenedores.Contains(contenedor.Creado ?? contenedor.Tipo) ? TamanoPorDefecto : 0;
            if (anchoContenedor == 0) continue;   // el formulario y los contenedores sin tamaño conocido no se juzgan

            int borde = posicion[0] + tamano[0];
            if (borde > anchoContenedor)
                yield return $"{c.Nombre}: borde derecho {borde} > ancho de {padre} ({anchoContenedor})";
        }
    }

    [Fact]
    public void ControlesAnclados_CabenEnSuContenedorAlAnclar()
    {
        var problemas = Formularios().SelectMany(f => Desbordes(Disenador.Cargar(f)).Select(p => f + " · " + p)).ToList();
        Assert.True(problemas.Count == 0, string.Join(Environment.NewLine, problemas));
    }

    [Fact]
    public void DetectaUnControlMasAnchoQueSuContenedorSinTamano()
    {
        var d = Disenador.Desde(@"
partial class F {
    private System.Windows.Forms.Panel tarjeta;
    private System.Windows.Forms.TextBox caja;
    private void InitializeComponent() {
        tarjeta = new Panel(); caja = new TextBox();
        caja.Location = new Point(22, 10); caja.Size = new Size(634, 20);
        caja.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        tarjeta.Controls.Add(caja);
    }
}");
        Assert.Single(Desbordes(d));
    }

    [Fact]
    public void AceptaUnControlQueCabeEnUnContenedorConTamano()
    {
        var d = Disenador.Desde(@"
partial class F {
    private System.Windows.Forms.Panel tarjeta;
    private System.Windows.Forms.TextBox caja;
    private void InitializeComponent() {
        tarjeta = new Panel(); caja = new TextBox();
        tarjeta.Size = new Size(972, 472);
        caja.Location = new Point(22, 10); caja.Size = new Size(928, 20);
        caja.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        tarjeta.Controls.Add(caja);
    }
}");
        Assert.Empty(Desbordes(d));
    }
}
