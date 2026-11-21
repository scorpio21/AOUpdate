using System;
using System.Drawing;
using System.Windows.Forms;

namespace AOUpdate
{
    /// <summary>Estilo visual WinForms para las ventanas Jira; no altera las operaciones de red.</summary>
    internal static class JiraModernUI
    {
        internal static readonly Color Fondo = Color.FromArgb(12, 24, 43);
        internal static readonly Color Panel = Color.FromArgb(23, 40, 64);
        internal static readonly Color Campo = Color.FromArgb(32, 53, 80);
        internal static readonly Color Borde = Color.FromArgb(51, 120, 163);
        internal static readonly Color Azul = Color.FromArgb(22, 135, 218);
        internal static readonly Color Verde = Color.FromArgb(39, 170, 117);
        internal static readonly Color Rojo = Color.FromArgb(190, 72, 83);
        internal static readonly Color Texto = Color.FromArgb(236, 245, 253);
        internal static readonly Color Tenue = Color.FromArgb(171, 201, 222);

        internal static void Aplicar(Form formulario)
        {
            formulario.BackColor = Fondo;
            formulario.ForeColor = Texto;
            formulario.Font = new Font("Segoe UI", 9.5f);
            formulario.AutoScaleMode = AutoScaleMode.Dpi;
            Recorrer(formulario);
        }

        private static void Recorrer(Control padre)
        {
            foreach (Control c in padre.Controls)
            {
                c.Font = new Font("Segoe UI", 9.5f);
                if (c is Button boton) EstilizarBoton(boton);
                else if (c is TextBox or ComboBox or ListBox)
                {
                    c.BackColor = Campo;
                    c.ForeColor = Texto;
                    if (c is TextBox entrada) entrada.BorderStyle = BorderStyle.FixedSingle;
                    if (c is ListBox lista) lista.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (c is GroupBox grupo)
                {
                    grupo.ForeColor = Tenue;
                    grupo.BackColor = Panel;
                }
                else if (c is Label etiqueta)
                {
                    etiqueta.ForeColor = etiqueta.Tag as string == "muted" ? Tenue : Texto;
                    etiqueta.BackColor = Color.Transparent;
                }
                else if (c is CheckBox casilla)
                {
                    casilla.ForeColor = Texto;
                    casilla.BackColor = Color.Transparent;
                }
                else if (c is Panel)
                {
                    if (c.Tag as string == "card") c.BackColor = Panel;
                    else c.BackColor = Color.Transparent;
                }
                Recorrer(c);
            }
        }

        internal static void EstilizarBoton(Button boton, string tipo = "")
        {
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 1;
            boton.FlatAppearance.BorderColor = Borde;
            boton.BackColor = tipo switch
            {
                "primary" => Azul,
                "success" => Verde,
                "danger" => Rojo,
                _ => Campo
            };
            boton.ForeColor = Color.White;
            boton.Cursor = Cursors.Hand;
            boton.UseVisualStyleBackColor = false;
            boton.MinimumSize = new Size(0, 31);
        }

        internal static Label Encabezado(string titulo) => new()
        {
            Text = titulo, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI Semibold", 11f, FontStyle.Bold), ForeColor = Texto
        };

        internal static bool Confirmar(IWin32Window propietario, string titulo, string pregunta, bool peligro = false)
        {
            using var dialogo = new FrmConfirmacionJira(titulo, pregunta, peligro);
            return dialogo.ShowDialog(propietario) == DialogResult.Yes;
        }
    }
}
