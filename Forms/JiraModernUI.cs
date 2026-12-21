using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    /// <summary>Estilo visual WinForms para las ventanas Jira; no altera las operaciones de red.</summary>
    internal static class JiraModernUI
    {
        internal static readonly Color Fondo = EstiloBotonOscuro.Fondo;
        internal static readonly Color Panel = EstiloBotonOscuro.Panel;
        internal static readonly Color Campo = EstiloBotonOscuro.Campo;
        internal static readonly Color Borde = EstiloBotonOscuro.Borde;
        internal static readonly Color Azul = EstiloBotonOscuro.Azul;
        internal static readonly Color Verde = EstiloBotonOscuro.Verde;
        internal static readonly Color Rojo = EstiloBotonOscuro.Rojo;
        internal static readonly Color Texto = EstiloBotonOscuro.Texto;
        internal static readonly Color Tenue = EstiloBotonOscuro.Tenue;

        // Tipo con el que se estilizó cada botón, para repintar su fondo al activarlo o desactivarlo.
        private static readonly ConditionalWeakTable<Button, string> Tipos = new();

        internal static void Aplicar(Form formulario)
        {
            formulario.BackColor = Fondo;
            formulario.ForeColor = Texto;
            // El cuerpo es azul marino en cualquier tema de la aplicación: la barra de título, también oscura.
            TemaControlesOscuro.AplicarBarraTitulo(formulario, true);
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
                    if (c is ComboBox combo) TemaControlesOscuro.AplicarComboOscuro(combo);
                    // Barras de desplazamiento oscuras en los cuadros multilínea y las listas; los de una línea no tienen.
                    if (c is TextBox { Multiline: true } || c is ListBox) TemaControlesOscuro.AplicarNativos(c, true);
                }
                else if (c is GroupBox grupo)
                {
                    grupo.ForeColor = Tenue;
                    grupo.BackColor = Panel;
                    if (grupo is GroupBoxTema marco) marco.ColorBorde = Borde;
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
            bool nuevo = !Tipos.TryGetValue(boton, out _);
            Tipos.Remove(boton);
            Tipos.Add(boton, tipo);
            if (nuevo) boton.EnabledChanged += (_, _) => AplicarFondo(boton);
            AplicarFondo(boton);
            boton.ForeColor = Color.White;
            boton.Cursor = Cursors.Hand;
            boton.UseVisualStyleBackColor = false;
            boton.MinimumSize = new Size(0, 31);
        }

        private static void AplicarFondo(Button boton)
        {
            if (Tipos.TryGetValue(boton, out var tipo))
                boton.BackColor = EstiloBotonOscuro.FondoBoton(tipo, boton.Enabled);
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
