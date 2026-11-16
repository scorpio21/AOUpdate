using System;
using System.Drawing;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmAOgodot
    {
        // La presentación es no modal. Sus controles y timer están definidos en el diseñador.
        private void NotificarResultado(string iconKey, string texto)
        {
            if (IsDisposed || Disposing || !IsHandleCreated) return;
            if (!GitToastPolicy.DebeMostrar(iconKey, texto)) return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => NotificarResultado(iconKey, texto)));
                return;
            }

            string mensaje = GitToastPolicy.Resumir(texto);
            bool error = iconKey == "error";
            lblToast.Text = (error ? "✕  " : "✓  ") + mensaje;
            Color fondo = config.ModoOscuro
                ? (error ? Color.FromArgb(84, 41, 45) : Color.FromArgb(38, 75, 57))
                : (error ? Color.FromArgb(255, 235, 235) : Color.FromArgb(228, 244, 234));
            panelToast.BackColor = fondo;
            lblToast.ForeColor = config.ModoOscuro ? Color.White
                : (error ? Color.FromArgb(140, 33, 40) : Color.FromArgb(30, 75, 51));
            btnCerrarToast.BackColor = fondo;
            btnCerrarToast.ForeColor = lblToast.ForeColor;
            btnCerrarToast.FlatAppearance.BorderSize = 0;
            panelToast.Visible = true;
            panelToast.BringToFront();
            timerToast.Stop();
            timerToast.Start();
        }

        private void AplicarTemaToast()
        {
            if (!panelToast.Visible) return;
            bool error = lblToast.Text.StartsWith("✕", StringComparison.Ordinal);
            Color fondo = config.ModoOscuro
                ? (error ? Color.FromArgb(84, 41, 45) : Color.FromArgb(38, 75, 57))
                : (error ? Color.FromArgb(255, 235, 235) : Color.FromArgb(228, 244, 234));
            panelToast.BackColor = fondo;
            lblToast.ForeColor = config.ModoOscuro ? Color.White
                : (error ? Color.FromArgb(140, 33, 40) : Color.FromArgb(30, 75, 51));
            btnCerrarToast.BackColor = fondo;
            btnCerrarToast.ForeColor = lblToast.ForeColor;
        }

        private void timerToast_Tick(object sender, EventArgs e) => OcultarToast();
        private void btnCerrarToast_Click(object sender, EventArgs e) => OcultarToast();
        private void OcultarToast()
        {
            timerToast.Stop();
            panelToast.Visible = false;
        }
    }
}
