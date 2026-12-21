using AOUpdate.Core;
using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace AOUpdate
{
    /// <summary>Visor de lectura; los controles se declaran en FrmVisorCodigo.Designer.cs.</summary>
    public partial class FrmVisorCodigo : Form
    {
        // Constructor sin argumentos para Visual Studio Designer.
        public FrmVisorCodigo() { InitializeComponent(); IconosPersonalizadosVentana.Registrar(this); }

        public FrmVisorCodigo(string archivo, int linea, bool modoOscuro) : this()
        {

            var texto = File.ReadAllText(archivo);
            if (texto.IndexOf('\0') >= 0) throw new InvalidOperationException("No se pueden mostrar archivos binarios.");
            Text = $"{Path.GetFileName(archivo)} — AOUpdate";
            lblUbicacion.Text = $"{archivo} · Línea {linea}";
            editor.Text = texto;
            // El margen es un control independiente y no modifica el contenido del archivo.
            var cifras = Math.Max(3, editor.Lines.Length.ToString(CultureInfo.InvariantCulture).Length);
            layoutCodigo.ColumnStyles[0].Width = Math.Max(54, cifras * 10 + 16);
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
            panelNumerosLinea.BackColor = modoOscuro ? Color.FromArgb(35, 39, 46) : Color.FromArgb(231, 236, 243);
            panelNumerosLinea.ForeColor = modoOscuro ? Color.FromArgb(180, 193, 214) : Color.FromArgb(82, 95, 113);
            panelNumerosLinea.Invalidate();
            btnCerrar.BackColor = modoOscuro ? Color.FromArgb(58, 65, 78) : Color.FromArgb(223, 233, 243);
            btnCerrar.ForeColor = textoColor;
            TemaControlesOscuro.AplicarBarraTitulo(this, modoOscuro);
            TemaControlesOscuro.AplicarBordeTexto(editor, modoOscuro);
            // El tema nativo se aplica al crear el manejador y altera el desplazamiento inicial: se vuelve a mostrar la línea.
            Shown += (_, _) => editor.ScrollToCaret();
            editor.Focus();
        }

        private void panelNumerosLinea_Paint(object sender, PaintEventArgs e)
        {
            if (editor.Lines.Length == 0) return;

            // Las posiciones se consultan al RichTextBox: se respetan el scroll vertical,
            // el tamaño de letra y las diferencias de DPI, sin duplicar el editor.
            var primerCaracterVisible = editor.GetCharIndexFromPosition(new Point(1, 1));
            var primeraLinea = Math.Max(0, editor.GetLineFromCharIndex(primerCaracterVisible));
            var altoLinea = Math.Max(1, TextRenderer.MeasureText("0", editor.Font,
                new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding).Height);
            var lineaActiva = editor.GetLineFromCharIndex(editor.SelectionStart);
            var total = editor.Lines.Length;
            var ancho = panelNumerosLinea.ClientSize.Width;

            for (var i = primeraLinea; i < total; i++)
            {
                var posicion = editor.GetFirstCharIndexFromLine(i);
                if (posicion < 0) continue;
                var y = editor.GetPositionFromCharIndex(posicion).Y;
                if (y > panelNumerosLinea.ClientSize.Height) break;
                if (y + altoLinea < 0) continue;

                var rectangulo = new Rectangle(0, y, Math.Max(0, ancho - 6), altoLinea + 2);
                TextRenderer.DrawText(e.Graphics, (i + 1).ToString(CultureInfo.InvariantCulture),
                    editor.Font, rectangulo,
                    i == lineaActiva ? Color.DodgerBlue : panelNumerosLinea.ForeColor,
                    TextFormatFlags.Right | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            }
        }

        private void editor_VScroll(object sender, EventArgs e) => panelNumerosLinea.Invalidate();
        private void editor_MouseWheel(object sender, MouseEventArgs e) => panelNumerosLinea.Invalidate();
        private void editor_SelectionChanged(object sender, EventArgs e) => panelNumerosLinea.Invalidate();
        private void editor_Resize(object sender, EventArgs e) => panelNumerosLinea.Invalidate();

        private void btnCerrar_Click(object sender, EventArgs e) => Close();
    }
}
