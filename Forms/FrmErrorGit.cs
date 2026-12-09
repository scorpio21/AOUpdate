using AOUpdate.Core;
using System;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmErrorGit : Form
    {
        public FrmErrorGit()
        {
            InitializeComponent(); IconosPersonalizadosVentana.Registrar(this);
        }

        public FrmErrorGit(string titulo, string detalle, bool oscuro) : this()
        {
            Text = titulo;
            txtDetalle.Text = detalle;
            // Ajustes de ejecución: mantener Designer.cs y resx intactos.
            txtDetalle.WordWrap = true;
            txtDetalle.ScrollBars = ScrollBars.Vertical;
            txtDetalle.TabStop = false;
            btnCopiar.Width = 150;
            foreach (var boton in new[] { btnCopiar, btnCerrar })
                boton.FlatStyle = FlatStyle.Flat;
            TemaConfiguracion.Aplicar(this, oscuro);
            IconosBotonesSecundarios.Aplicar(this, PreferenciasIconos.Cargar(IconosPersonalizadosVentana.Ruta));
            TemaControlesOscuro.AplicarNativos(this, oscuro);
            var ayuda = new AyudaEmergente(oscuro);
            ayuda.SetToolTip(btnCopiar, "Copia el detalle completo. Revisa si contiene datos privados antes de compartirlo.", "Copiar detalle");
            ayuda.SetToolTip(btnCerrar, "Cierra el mensaje sin modificar el repositorio.", "Cerrar");
            Disposed += (_, _) => ayuda.Dispose();
            Shown += (_, _) =>
            {
                txtDetalle.Select(0, 0);
                btnCerrar.Focus();
            };
        }

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            try { Clipboard.SetText(txtDetalle.Text); lblAviso.Text = "Copiado. Revisa si contiene datos privados antes de compartirlo."; }
            catch (System.Runtime.InteropServices.ExternalException) { lblAviso.Text = "No se pudo acceder al portapapeles. Inténtalo de nuevo."; }
        }
    }
}
