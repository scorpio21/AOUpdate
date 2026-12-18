using Xunit;

namespace AOUpdate.Tests;

// Issue #55: la ayuda que lee los diseñadores como estructura.
public sealed class DisenadorTests
{
    private const string Ejemplo = """
        namespace X
        {
            partial class FrmEjemplo
            {
                private System.Windows.Forms.Button btnUno;
                private Panel panel;
                private TableLayoutPanel tabla;
                private ComboBox cmb;
                private TextBox txtMensaje;
                private ToolStripMenuItem menuHerramientas;
                private ToolStripMenuItem menuUno;

                private void InitializeComponent()
                {
                    btnUno = new Button();
                    txtMensaje = new TextBoxEspecial();
                    menuHerramientas.DropDownItems.AddRange(new ToolStripItem[] { menuUno });
                    // comentario que no debe molestar
                    this.btnUno.Text   =   "Uno";
                    btnUno.Size = new Size(100, 32);
                    btnUno.FlatAppearance.BorderSize = 0;
                    this.btnUno.Click += this.btnUno_Click;
                    cmb.Items.AddRange(new object[] { "A", "B" });
                    panel.Controls.Add(btnUno);
                    tabla.Controls.Add(panel, 0, 1);
                    Controls.AddRange(new Control[] { tabla, cmb });
                    this.ClientSize = new Size(800, 600);
                    Text = "Ventana";
                }
            }
        }
        """;

    [Fact]
    public void LeePropiedadesSinImportarElFormato()
    {
        var b = Disenador.Desde(Ejemplo).Control("btnUno");
        Assert.Equal("Button", b.Tipo);
        Assert.Equal("Uno", b.Propiedad("Text"));
        Assert.Equal(new[] { 100, 32 }, b.Numeros("Size"));
        Assert.Equal("0", b.Propiedad("FlatAppearance.BorderSize"));
        Assert.Null(b.Propiedad("Visible"));
    }

    [Fact]
    public void LeeEventosPadresYElementos()
    {
        var d = Disenador.Desde(Ejemplo);
        Assert.Equal("btnUno_Click", d.Control("btnUno").Evento("Click"));
        Assert.Equal("panel", d.Control("btnUno").Padre);
        Assert.Equal("tabla", d.Control("panel").Padre);
        Assert.Equal(Disenador.Formulario, d.Control("tabla").Padre);
        Assert.Equal(new[] { "tabla", "cmb" }, d.Propio.Hijos);
        Assert.Equal(new[] { "A", "B" }, d.Control("cmb").Elementos);
    }

    [Fact]
    public void LeePropiedadesDelFormulario()
    {
        var d = Disenador.Desde(Ejemplo);
        Assert.Equal(new[] { 800, 600 }, d.Propio.Numeros("ClientSize"));
        Assert.Equal("Ventana", d.Propio.Propiedad("Text"));
    }

    [Fact]
    public void LeeElTipoDeCreacionYLosSubmenus()
    {
        var d = Disenador.Desde(Ejemplo);
        Assert.Equal("TextBox", d.Control("txtMensaje").Tipo);
        Assert.Equal("TextBoxEspecial", d.Control("txtMensaje").Creado);
        Assert.Equal("Button", d.Control("btnUno").Creado);
        Assert.Null(d.Control("cmb").Creado);
        Assert.Equal(new[] { "menuUno" }, d.Control("menuHerramientas").Elementos);
        Assert.DoesNotContain(d.Controles, c => c.Nombre == Disenador.Formulario);
    }

    [Fact]
    public void ControlInexistenteDaUnErrorClaro()
    {
        var error = Assert.Throws<KeyNotFoundException>(() => Disenador.Desde(Ejemplo).Control("btnDos"));
        Assert.Contains("btnDos", error.Message);
    }

    [Fact]
    public void CargaTodosLosDisenadoresDelProyecto()
    {
        var archivos = Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures"), "*.Designer.txt");
        Assert.NotEmpty(archivos);
        foreach (var archivo in archivos)
        {
            var nombre = Path.GetFileName(archivo)[..^".Designer.txt".Length];
            var d = Disenador.Cargar(nombre);
            Assert.True(d.Propio.Hijos.Count > 0 || d.Existe("components"), nombre + ": no se leyó ningún control.");
        }
    }
}
