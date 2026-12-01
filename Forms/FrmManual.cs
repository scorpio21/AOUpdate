using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace AOUpdate;

public partial class FrmManual : Form
{
    public FrmManual() { InitializeComponent(); }

    public FrmManual(bool oscuro) : this()
    {
        if (IconosPersonalizadosVentana.EnDisenador(this)) return;
        IconosPersonalizadosVentana.Registrar(this);
        TemaConfiguracion.Aplicar(this, oscuro);
        TemaControlesOscuro.Aplicar(this, oscuro);
        bool altoContraste = SystemInformation.HighContrast;
        txtManual.BackColor = altoContraste ? SystemColors.Window : oscuro ? Color.FromArgb(40, 40, 43) : Color.White;
        txtManual.ForeColor = altoContraste ? SystemColors.WindowText : oscuro ? Color.WhiteSmoke : Color.FromArgb(31, 31, 31);
        CargarManual(altoContraste ? SystemColors.WindowText : oscuro ? Color.FromArgb(125, 195, 255) : Color.FromArgb(20, 93, 160));
        var ayuda = new AyudaEmergente(oscuro);
        ayuda.SetToolTip(btnCerrar, "Cierra el manual y vuelve a la ventana principal.");
        Disposed += (_, _) => ayuda.Dispose();
        ActiveControl = btnCerrar;
    }

    private void CargarManual(Color acento)
    {
        using var recurso = typeof(FrmManual).Assembly.GetManifestResourceStream("AOUpdate.Manual.txt");
        if (recurso == null)
        {
            txtManual.Text = "No se encuentra el manual integrado. Comprueba la instalación de AOUpdate.";
            return;
        }
        using var lector = new StreamReader(recurso);
        using var titulo = new Font(txtManual.Font.FontFamily, 18F, FontStyle.Bold);
        using var seccion = new Font(txtManual.Font.FontFamily, 13F, FontStyle.Bold);
        string linea;
        bool primera = true;
        while ((linea = lector.ReadLine()) != null)
        {
            bool encabezado = linea.StartsWith("# ", StringComparison.Ordinal);
            txtManual.Select(txtManual.TextLength, 0);
            txtManual.SelectionFont = primera ? titulo : encabezado ? seccion : txtManual.Font;
            txtManual.SelectionColor = primera || encabezado ? acento : txtManual.ForeColor;
            txtManual.AppendText((encabezado ? linea.Substring(2) : linea) + "\n");
            primera = false;
        }
        txtManual.Select(0, 0);
        txtManual.ScrollToCaret();
    }
}
