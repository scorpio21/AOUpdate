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

        private void AplicarIconosBotones(Dictionary<string, string> preferencias)
        {
            foreach (var (boton, _) in EnumerarBotonesPrincipales())
            {
                var original = ObtenerOriginalBoton(boton);
                Bitmap nueva = null;
                if (preferencias.TryGetValue(DestinosIconos.IdBoton(nameof(FrmAOgodot), boton.Name), out var clave))
                {
                    using var icono = FrmGestorIconos.IconoRecurso(clave);
                    if (icono != null)
                    {
                        using var pequeno = new Icon(icono, 16, 16);
                        nueva = pequeno.ToBitmap();
                    }
                }
                if (personalizadosBotones.Remove(boton, out var anterior))
                {
                    boton.Image = original.Imagen;
                    boton.ImageAlign = original.Alineacion;
                    boton.TextImageRelation = original.Relacion;
                    anterior.Dispose();
                }
                if (nueva != null)
                {
                    boton.Image = nueva;
                    boton.ImageAlign = ContentAlignment.MiddleCenter;
                    boton.TextImageRelation = TextImageRelation.ImageBeforeText;
                    personalizadosBotones[boton] = nueva;
                }
            }
        }
    }
}
