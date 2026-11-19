using System;
using AOUpdate.Core;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace AOUpdate
{
    public partial class FrmMensajeCommit : Form
    {
        public string Mensaje => GitIssueCommitMessage.Crear(txtMensaje.Text, txtIncidencia.Text, chkCerrarIncidencia.Checked);

        public string[] ArchivosSeleccionados => GitCommitFileSelection.RutasSeleccionadas(
            listaArchivos.CheckedItems.Cast<GitCommitFileSelection.Item>());

        public FrmMensajeCommit(IReadOnlyList<GitCommitFileSelection.Item> archivos, bool modoOscuro)
        {
            InitializeComponent();
            foreach (var archivo in archivos)
                listaArchivos.Items.Add(archivo, true);
            listaArchivos.DisplayMember = nameof(GitCommitFileSelection.Item.Etiqueta);
            AplicarTema(modoOscuro);
            btnSubir.Click += ValidarAntesDeSubir;
        }

        private void ValidarAntesDeSubir(object sender, EventArgs e)
        {
            try
            {
                _ = Mensaje;
                if (ArchivosSeleccionados.Length == 0)
                    throw new ArgumentException("Selecciona al menos un archivo para el commit.");
            }
            catch (ArgumentException ex)
            {
                DialogResult = DialogResult.None;
                MessageBox.Show(this, ex.Message, "Mensaje de commit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AplicarTema(bool oscuro)
        {
            Color fondo = oscuro ? Color.FromArgb(30, 30, 30) : SystemColors.Control;
            Color texto = oscuro ? Color.WhiteSmoke : SystemColors.ControlText;
            Color campo = oscuro ? Color.FromArgb(45, 45, 48) : SystemColors.Window;
            Color textoCampo = oscuro ? Color.WhiteSmoke : SystemColors.WindowText;

            BackColor = fondo;
            ForeColor = texto;
            tabla.BackColor = fondo;
            botones.BackColor = fondo;
            lblMensaje.BackColor = fondo;
            lblMensaje.ForeColor = texto;
            lblArchivos.BackColor = fondo;
            lblArchivos.ForeColor = texto;

            txtIncidencia.BackColor = campo;
            txtIncidencia.ForeColor = textoCampo;
            chkCerrarIncidencia.ForeColor = texto;
            lblIncidencia.ForeColor = texto;
            lblNotaIncidencia.ForeColor = texto;
            txtMensaje.BackColor = campo;
            txtMensaje.ForeColor = textoCampo;
            listaArchivos.BackColor = campo;
            listaArchivos.ForeColor = textoCampo;

            foreach (Button boton in new[] { btnSubir, btnCancelar })
            {
                boton.UseVisualStyleBackColor = false;
                boton.FlatStyle = FlatStyle.Flat;
                boton.BackColor = oscuro ? Color.FromArgb(65, 65, 68) : Color.FromArgb(235, 235, 235);
                boton.ForeColor = oscuro ? Color.WhiteSmoke : Color.Black;
                boton.FlatAppearance.BorderColor = oscuro ? Color.FromArgb(105, 105, 110) : Color.FromArgb(180, 180, 180);
            }
        }
    }
}
