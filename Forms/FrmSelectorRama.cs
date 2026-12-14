using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmSelectorRama : Form
    {
        public string RamaSeleccionada { get; private set; } = string.Empty;

        public FrmSelectorRama(IEnumerable<string> ramasLocales, string ramaConfigurada, string ramaActual, bool modoOscuro)
        {
            InitializeComponent(); IconosPersonalizadosVentana.Registrar(this);
            var nombres = new[] { ramaActual, ramaConfigurada, "main", "aolibre" }
                .Concat(ramasLocales ?? Enumerable.Empty<string>())
                .Where(r => !string.IsNullOrWhiteSpace(r))
                .Select(r => r.Trim())
                .Distinct(StringComparer.Ordinal)
                .ToArray();
            cmbRamas.Items.AddRange(nombres.Cast<object>().ToArray());
            cmbRamas.Text = !string.IsNullOrWhiteSpace(ramaActual) ? ramaActual : (ramaConfigurada ?? string.Empty);
            lblDetalle.Text = "Selecciona una rama o escribe su nombre. Si no existe, podrás crearla.";
            AplicarTema(modoOscuro);
        }

        private void AplicarTema(bool oscuro)
        {
            Color fondo = oscuro ? Color.FromArgb(30, 30, 30) : SystemColors.Control;
            Color texto = oscuro ? Color.WhiteSmoke : SystemColors.ControlText;
            Color detalle = oscuro ? Color.Gainsboro : SystemColors.GrayText;

            BackColor = fondo;
            ForeColor = texto;
            tabla.BackColor = fondo;
            barraBotones.BackColor = fondo;
            lblTitulo.ForeColor = texto;
            lblDetalle.ForeColor = detalle;

            // ComboBox editable: fondo y texto contrastados, incluso al escribir una rama nueva.
            cmbRamas.BackColor = oscuro ? Color.FromArgb(45, 45, 48) : SystemColors.Window;
            cmbRamas.ForeColor = oscuro ? Color.White : SystemColors.WindowText;

            // Evitar que el estilo visual del sistema ignore el fondo configurado.
            // Especialmente importante con el tema oscuro, que hereda ForeColor blanco.
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.FlatStyle = FlatStyle.Flat;
            btnAceptar.BackColor = oscuro ? Color.FromArgb(0, 102, 190) : Color.FromArgb(0, 120, 215);
            btnAceptar.ForeColor = Color.White;
            btnAceptar.FlatAppearance.BorderColor = oscuro ? Color.FromArgb(70, 140, 215) : Color.FromArgb(0, 95, 175);

            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.BackColor = oscuro ? Color.FromArgb(65, 65, 68) : Color.FromArgb(235, 235, 235);
            btnCancelar.ForeColor = oscuro ? Color.WhiteSmoke : Color.Black;
            btnCancelar.FlatAppearance.BorderColor = oscuro ? Color.FromArgb(105, 105, 110) : Color.FromArgb(180, 180, 180);
            TemaControlesOscuro.AplicarNativos(this, oscuro);
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            string nombre = cmbRamas.Text.Trim();
            if (nombre.Length == 0)
            {
                FrmDialogoTematico.Mostrar(this, "Selecciona o escribe una rama.", "Cambiar rama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            RamaSeleccionada = nombre;
            DialogResult = DialogResult.OK;
        }
    }
}
