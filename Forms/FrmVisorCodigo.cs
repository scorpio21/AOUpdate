using AOUpdate.Core;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace AOUpdate
{
    /// <summary>Visor de lectura; los controles se declaran en FrmVisorCodigo.Designer.cs.</summary>
    public partial class FrmVisorCodigo : Form
    {
        // Constructor sin argumentos para Visual Studio Designer.
        public FrmVisorCodigo() { InitializeComponent(); }

        public FrmVisorCodigo(string archivo, int linea, bool modoOscuro) : this()
        {
            Icon = IconosAplicacion.Principal;
            var texto = File.ReadAllText(archivo);
            if (texto.IndexOf('\0') >= 0) throw new InvalidOperationException("No se pueden mostrar archivos binarios.");
            Text = $"{Path.GetFileName(archivo)} — AOUpdate";
            lblUbicacion.Text = $"{archivo} · Línea {linea}";
            editor.Text = texto;
            var indiceLinea = Math.Clamp(linea - 1, 0, Math.Max(0, editor.Lines.Length - 1));
            var indiceCaracter = editor.GetFirstCharIndexFromLine(indiceLinea);
            if (indiceCaracter >= 0)
            {
                editor.SelectionStart = indiceCaracter;
                editor.SelectionLength = editor.Lines[indiceLinea].Length;
                editor.ScrollToCaret();
            }
            var fondo = modoOscuro ? Color.FromArgb(30, 32, 37) : Color.WhiteSmoke;
            var panel = modoOscuro ? Color.FromArgb(42, 45, 52) : Color.White;
            var textoColor = modoOscuro ? Color.WhiteSmoke : Color.FromArgb(29, 39, 52);
            BackColor = fondo;
            lblUbicacion.BackColor = fondo; lblUbicacion.ForeColor = textoColor;
            editor.BackColor = panel; editor.ForeColor = textoColor;
            btnCerrar.BackColor = modoOscuro ? Color.FromArgb(58, 65, 78) : Color.FromArgb(223, 233, 243);
            btnCerrar.ForeColor = textoColor;
            editor.Focus();
        }

        private void btnCerrar_Click(object sender, EventArgs e) => Close();
    }
}
