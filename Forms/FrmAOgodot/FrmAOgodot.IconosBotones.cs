using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    public partial class FrmAOgodot
    {
        private sealed record OriginalBoton(Image Imagen, ContentAlignment Alineacion, TextImageRelation Relacion);
        private readonly Dictionary<Button, OriginalBoton> originalesBotones = new();
        private readonly Dictionary<Button, Bitmap> personalizadosBotones = new();
        private AyudaEmergente ayudaBotonesPrincipales;

        private IEnumerable<(Button Boton, string Nombre)> EnumerarBotonesPrincipales()
        {
            foreach (var destino in DestinosIconos.BotonesPrincipales)
                if (Controls.Find(destino.Control, true).FirstOrDefault() is Button boton)
                    yield return (boton, destino.Nombre);
        }

        private OriginalBoton ObtenerOriginalBoton(Button boton)
        {
            if (!originalesBotones.TryGetValue(boton, out var original))
            {
                original = new(boton.Image, boton.ImageAlign, boton.TextImageRelation);
                originalesBotones[boton] = original;
                boton.Disposed += (_, _) =>
                {
                    if (personalizadosBotones.Remove(boton, out var imagen)) imagen.Dispose();
                    originalesBotones.Remove(boton);
                };
            }
            return original;
        }

        private static Bitmap CargarImagenBotonPrincipal(string clave)
        {
            using var icono = FrmGestorIconos.IconoRecurso(clave);
            if (icono == null) return null;
            using var pequeno = new Icon(icono, 16, 16);
            return pequeno.ToBitmap();
        }

        private void AplicarEstiloBotonesPrincipales()
        {
            // La paleta y el acento ya han sido aplicados; solo compartir la forma y los estados.
            foreach (var (boton, _) in EnumerarBotonesPrincipales())
            {
                boton.FlatStyle = FlatStyle.Flat;
                boton.UseVisualStyleBackColor = false;
                bool altoContraste = SystemInformation.HighContrast;
                if (altoContraste)
                {
                    boton.BackColor = SystemColors.Control;
                    boton.ForeColor = SystemColors.ControlText;
                    boton.FlatAppearance.BorderColor = SystemColors.WindowText;
                }
                Color Mezclar(float proporcion) => Color.FromArgb(
                    (int)(boton.BackColor.R + (boton.ForeColor.R - boton.BackColor.R) * proporcion),
                    (int)(boton.BackColor.G + (boton.ForeColor.G - boton.BackColor.G) * proporcion),
                    (int)(boton.BackColor.B + (boton.ForeColor.B - boton.BackColor.B) * proporcion));
                TemaConfiguracion.AplicarFormaBoton(boton,
                    altoContraste ? SystemColors.Highlight : Mezclar(0.10f),
                    altoContraste ? SystemColors.Highlight : Mezclar(0.18f));
            }
        }

        private void AplicarIconosBotones(Dictionary<string, string> preferencias)
        {
            if (ayudaBotonesPrincipales == null)
            {
                ayudaBotonesPrincipales = new AyudaEmergente(config.ModoOscuro);
                Disposed += (_, _) => ayudaBotonesPrincipales.Dispose();
            }
            ayudaBotonesPrincipales.ModoOscuro = config.ModoOscuro;
            foreach (var (boton, _) in EnumerarBotonesPrincipales())
            {
                var original = ObtenerOriginalBoton(boton);
                var destino = DestinosIconos.BotonesPrincipales.First(d => d.Control == boton.Name);
                Bitmap nueva = null;
                if (preferencias.TryGetValue(DestinosIconos.IdBoton(nameof(FrmAOgodot), boton.Name), out var clave))
                    nueva = CargarImagenBotonPrincipal(clave);
                if (nueva == null && destino.IconoPredeterminado != null)
                    nueva = CargarImagenBotonPrincipal(destino.IconoPredeterminado);
                if (destino.Ayuda != null)
                    ayudaBotonesPrincipales.SetToolTip(boton, destino.Ayuda, destino.Nombre);
                if (personalizadosBotones.Remove(boton, out var anterior))
                {
                    boton.Image = original.Imagen;
                    boton.ImageAlign = original.Alineacion;
                    boton.TextImageRelation = original.Relacion;
                    anterior.Dispose();
                }
                if (nueva != null)
                {
                    if (boton == btnActualizar) boton.Text = destino.Nombre;
                    else if (boton == btnAgregarRepositorio) boton.Text = "Añadir";
                    else if (boton == btnQuitarRepositorio) boton.Text = "Quitar";
                    else if (boton == btnCancelarOperacion) boton.Text = "Cancelar";
                    boton.Image = nueva;
                    boton.ImageAlign = ContentAlignment.MiddleCenter;
                    boton.TextImageRelation = TextImageRelation.ImageBeforeText;
                    personalizadosBotones[boton] = nueva;
                }
            }
        }
    }
}
