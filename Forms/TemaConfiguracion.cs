using System.Drawing;
using System.Drawing.Drawing2D;
using Krypton.Toolkit;
using System.Windows.Forms;

namespace AOUpdate
{
    internal static class TemaConfiguracion
    {
        internal static void Aplicar(Form form, bool oscuro)
        {
            bool altoContraste = SystemInformation.HighContrast;
            Color fondo = altoContraste ? SystemColors.Window : oscuro ? Color.FromArgb(30, 30, 30) : Color.FromArgb(247, 248, 250);
            Color tarjeta = altoContraste ? SystemColors.Window : oscuro ? Color.FromArgb(40, 40, 43) : Color.White;
            Color texto = altoContraste ? SystemColors.WindowText : oscuro ? Color.WhiteSmoke : Color.FromArgb(31, 31, 31);
            Color ayuda = altoContraste ? texto : oscuro ? Color.FromArgb(180, 188, 200) : Color.FromArgb(77, 85, 95);
            Color borde = altoContraste ? SystemColors.WindowText : oscuro ? Color.FromArgb(85, 91, 102) : Color.FromArgb(205, 212, 222);
            form.BackColor = fondo;
            form.ForeColor = texto;
            void Pintar(Control padre)
            {
                foreach (Control c in padre.Controls)
                {
                    c.BackColor = c is Panel || c is ListBox || c is TextBox || c is ComboBox ? tarjeta : padre.BackColor;
                    c.ForeColor = Equals(c.Tag, "ayuda") ? ayuda : texto;
                    if (c is KryptonComboBox krypton)
                    {
                        krypton.PaletteMode = altoContraste ? PaletteMode.ProfessionalSystem : oscuro ? PaletteMode.Microsoft365Black : PaletteMode.Microsoft365White;
                        // Krypton vuelve a aplicar la paleta al control nativo durante el dibujo.
                        // Definir los estados de Krypton, no solo BackColor del ComboBox alojado.
                        Color seleccion = altoContraste ? SystemColors.Highlight : Color.FromArgb(15, 108, 189);
                        Color textoSeleccion = altoContraste ? SystemColors.HighlightText : Color.White;
                        krypton.StateCommon.ComboBox.Back.Color1 = tarjeta;
                        krypton.StateCommon.ComboBox.Border.Color1 = borde;
                        krypton.StateCommon.ComboBox.Content.Color1 = texto;
                        krypton.StateNormal.ComboBox.Back.Color1 = tarjeta;
                        krypton.StateNormal.ComboBox.Border.Color1 = borde;
                        krypton.StateNormal.ComboBox.Content.Color1 = texto;
                        krypton.StateActive.ComboBox.Back.Color1 = tarjeta;
                        krypton.StateActive.ComboBox.Border.Color1 = altoContraste ? borde : seleccion;
                        krypton.StateActive.ComboBox.Content.Color1 = texto;
                        krypton.StateDisabled.ComboBox.Back.Color1 = tarjeta;
                        krypton.StateDisabled.ComboBox.Content.Color1 = ayuda;
                        krypton.StateCommon.DropBack.Color1 = tarjeta;
                        krypton.StateCommon.DropBack.Color2 = tarjeta;
                        krypton.StateCommon.DropBack.ColorStyle = PaletteColorStyle.Solid;
                        krypton.StateCommon.Item.Back.Color1 = tarjeta;
                        krypton.StateCommon.Item.Back.Color2 = tarjeta;
                        krypton.StateCommon.Item.Back.ColorStyle = PaletteColorStyle.Solid;
                        krypton.StateCommon.Item.Content.ShortText.Color1 = texto;
                        krypton.StateNormal.Item.Back.Color1 = tarjeta;
                        krypton.StateNormal.Item.Back.Color2 = tarjeta;
                        krypton.StateNormal.Item.Back.ColorStyle = PaletteColorStyle.Solid;
                        krypton.StateNormal.Item.Content.ShortText.Color1 = texto;
                        krypton.StateTracking.Item.Back.Color1 = seleccion;
                        krypton.StateTracking.Item.Back.Color2 = seleccion;
                        krypton.StateTracking.Item.Back.ColorStyle = PaletteColorStyle.Solid;
                        krypton.StateTracking.Item.Content.ShortText.Color1 = textoSeleccion;
                        // El botón nativo plano puede pintar un fondo amarillo ajeno a la paleta.
                        // Dejar a Krypton controlar su propio dibujo y la lista desplegable.
                        var nativo = krypton.ComboBox;
                        nativo.DrawItem -= DibujarCombo;
                        nativo.DrawMode = DrawMode.Normal;
                        nativo.FlatStyle = FlatStyle.Standard;
                        nativo.BackColor = tarjeta;
                        nativo.ForeColor = texto;
                        FondoEditableKrypton.Aplicar(krypton, oscuro && !altoContraste, tarjeta, texto, ayuda);
                        krypton.Invalidate(true);
                        continue;
                    }
                    if (c is Panel panel && Equals(panel.Tag, "tarjeta") && panel.Name != "panelFooter")
                    {
                        Redondear(panel);
                        panel.SizeChanged -= ActualizarForma;
                        panel.SizeChanged += ActualizarForma;
                    }
                    if (c is Panel campo && Equals(campo.Tag, "campo"))
                    {
                        campo.Paint -= PintarCampo;
                        campo.Paint += PintarCampo;
                        foreach (Control entrada in campo.Controls)
                        {
                            entrada.Enter -= RepintarCampo;
                            entrada.Leave -= RepintarCampo;
                            entrada.Enter += RepintarCampo;
                            entrada.Leave += RepintarCampo;
                        }
                        campo.Invalidate();
                    }
                    if (c is Button boton)
                    {
                        bool principal = Equals(boton.Tag, "primario"), destructivo = Equals(boton.Tag, "destructivo");
                        boton.UseVisualStyleBackColor = false;
                        boton.BackColor = altoContraste ? SystemColors.Control : principal ? Color.FromArgb(15, 108, 189) : destructivo ? Color.FromArgb(160, 48, 48) : tarjeta;
                        boton.ForeColor = !altoContraste && (principal || destructivo) ? Color.White : texto;
                        boton.FlatAppearance.BorderColor = principal || destructivo ? boton.BackColor : borde;
                        AplicarFormaBoton(boton,
                            altoContraste ? SystemColors.Highlight : principal ? Color.FromArgb(20, 125, 210) : destructivo ? Color.FromArgb(185, 55, 55) : oscuro ? Color.FromArgb(54, 54, 58) : Color.FromArgb(232, 239, 248),
                            altoContraste ? SystemColors.Highlight : principal ? Color.FromArgb(12, 87, 153) : destructivo ? Color.FromArgb(135, 40, 40) : oscuro ? Color.FromArgb(65, 65, 69) : Color.FromArgb(220, 230, 242));
                    }
                    if (c is ComboBox combo)
                    {
                        combo.FlatStyle = FlatStyle.Flat;
                        if (combo.DropDownStyle == ComboBoxStyle.DropDownList)
                        {
                            combo.DrawMode = altoContraste ? DrawMode.Normal : DrawMode.OwnerDrawFixed;
                            combo.DrawItem -= DibujarCombo;
                            if (!altoContraste) combo.DrawItem += DibujarCombo;
                        }
                    }
                    Pintar(c);
                }
            }
            Pintar(form);
            TemaControlesOscuro.AplicarNativos(form, oscuro);
        }

        // Reutilizable en ventanas con una paleta propia: no cambia fondo, texto ni acento.
        internal static void AplicarFormaBoton(Button boton, Color sobre, Color pulsado)
        {
            bool altoContraste = SystemInformation.HighContrast;
            boton.FlatAppearance.BorderSize = altoContraste ? 1 : 0;
            boton.FlatAppearance.MouseOverBackColor = sobre;
            boton.FlatAppearance.MouseDownBackColor = pulsado;
            boton.Paint -= PintarBordeBoton;
            boton.Paint += PintarBordeBoton;
            Redondear(boton);
            boton.SizeChanged -= ActualizarForma;
            boton.SizeChanged += ActualizarForma;
            boton.Paint -= PintarDeshabilitado;
            boton.Paint += PintarDeshabilitado;
            boton.Invalidate();
        }

        private static void RepintarCampo(object sender, EventArgs e) => ((Control)sender).Parent?.Invalidate();

        private static void PintarCampo(object sender, PaintEventArgs e)
        {
            var campo = (Panel)sender;
            Color color = SystemInformation.HighContrast ? SystemColors.WindowText : campo.ContainsFocus ? Color.FromArgb(15, 108, 189) : campo.BackColor.GetBrightness() < 0.5f ? Color.FromArgb(85, 91, 102) : Color.FromArgb(205, 212, 222);
            using var lapiz = new Pen(color);
            if (campo.Width > 1 && campo.Height > 1) e.Graphics.DrawRectangle(lapiz, 0, 0, campo.Width - 1, campo.Height - 1);
        }

        private static void ActualizarForma(object sender, EventArgs e) => Redondear((Control)sender);

        private static void Redondear(Control control)
        {
            int radio = Math.Max(1, (int)Math.Round(8 * control.DeviceDpi / 96.0));
            int d = radio * 2, w = control.Width, h = control.Height;
            Region anterior = control.Region;
            if (SystemInformation.HighContrast || w <= d || h <= d) control.Region = null;
            else
            {
                using var ruta = new GraphicsPath();
                ruta.AddArc(0, 0, d, d, 180, 90);
                ruta.AddArc(w - d, 0, d, d, 270, 90);
                ruta.AddArc(w - d, h - d, d, d, 0, 90);
                ruta.AddArc(0, h - d, d, d, 90, 90);
                ruta.CloseFigure();
                control.Region = new Region(ruta);
            }
            anterior?.Dispose();
        }

        private static void DibujarCombo(object sender, DrawItemEventArgs e)
        {
            var combo = (ComboBox)sender;
            bool seleccionado = (e.State & DrawItemState.Selected) != 0;
            using var pincel = new SolidBrush(seleccionado ? Color.FromArgb(15, 108, 189) : combo.BackColor);
            e.Graphics.FillRectangle(pincel, e.Bounds);
            string texto = e.Index >= 0 && e.Index < combo.Items.Count ? combo.GetItemText(combo.Items[e.Index]) : combo.Text;
            TextRenderer.DrawText(e.Graphics, texto, combo.Font, Rectangle.Inflate(e.Bounds, -4, 0), seleccionado ? Color.White : combo.ForeColor, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            e.DrawFocusRectangle();
        }

        private static void PintarBordeBoton(object sender, PaintEventArgs e)
        {
            var boton = (Button)sender;
            if (SystemInformation.HighContrast || Equals(boton.Tag, "primario") || Equals(boton.Tag, "destructivo")) return;
            int d = Math.Max(2, (int)Math.Round(16 * boton.DeviceDpi / 96.0));
            int w = boton.ClientSize.Width - 3, h = boton.ClientSize.Height - 3;
            if (w <= d || h <= d) return;
            using var ruta = new GraphicsPath();
            ruta.AddArc(1, 1, d, d, 180, 90);
            ruta.AddArc(1 + w - d, 1, d, d, 270, 90);
            ruta.AddArc(1 + w - d, 1 + h - d, d, d, 0, 90);
            ruta.AddArc(1, 1 + h - d, d, d, 90, 90);
            ruta.CloseFigure();
            using var lapiz = new Pen(boton.FlatAppearance.BorderColor);
            var estado = e.Graphics.Save();
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.DrawPath(lapiz, ruta);
            e.Graphics.Restore(estado);
        }

        private static void PintarDeshabilitado(object sender, PaintEventArgs e)
        {
            var boton = (Button)sender;
            if (boton.Enabled || boton.ImageList != null || SystemInformation.HighContrast) return;
            // Con icono solo se sabe repetir la disposición «icono antes del texto» (barra principal);
            // en otros casos se deja el dibujo de Windows.
            if (boton.Image != null && boton.TextImageRelation != TextImageRelation.ImageBeforeText) return;
            var area = Rectangle.Inflate(boton.ClientRectangle, -2, -2);
            if (area.Width <= 0 || area.Height <= 0) return;
            using var fondo = new SolidBrush(boton.BackColor);
            e.Graphics.FillRectangle(fondo, area);
            // Windows pinta el texto desactivado con un gris oscuro que no se lee en tema oscuro.
            Color texto = ColorDeshabilitado(boton.ForeColor, boton.BackColor);
            const TextFormatFlags formato = TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine;
            if (boton.Image == null)
            {
                TextRenderer.DrawText(e.Graphics, boton.Text, boton.Font, area, texto, formato);
                return;
            }
            var imagen = boton.Image;
            int separacion = Math.Max(2, (int)Math.Round(4 * boton.DeviceDpi / 96.0));
            Size medida = TextRenderer.MeasureText(e.Graphics, boton.Text, boton.Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            int ancho = Math.Min(area.Width, imagen.Width + separacion + medida.Width);
            int x = area.X + (area.Width - ancho) / 2;
            int y = area.Y + (area.Height - imagen.Height) / 2;
            using (var atributos = new System.Drawing.Imaging.ImageAttributes())
            {
                atributos.SetColorMatrix(new System.Drawing.Imaging.ColorMatrix { Matrix33 = 0.5f });
                e.Graphics.DrawImage(imagen, new Rectangle(x, y, imagen.Width, imagen.Height), 0, 0, imagen.Width, imagen.Height, GraphicsUnit.Pixel, atributos);
            }
            var zonaTexto = Rectangle.FromLTRB(x + imagen.Width + separacion, area.Top, area.Right, area.Bottom);
            if (zonaTexto.Width > 0)
                TextRenderer.DrawText(e.Graphics, boton.Text, boton.Font, zonaTexto, texto,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }

        /// <summary>Texto atenuado que sigue siendo legible: 60 % del color del texto sobre el fondo.</summary>
        internal static Color ColorDeshabilitado(Color texto, Color fondo) => Color.FromArgb(
            fondo.R + (int)((texto.R - fondo.R) * 0.6f),
            fondo.G + (int)((texto.G - fondo.G) * 0.6f),
            fondo.B + (int)((texto.B - fondo.B) * 0.6f));
    }
}
