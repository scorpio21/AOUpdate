using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    internal static class IconosPersonalizadosVentana
    {
        internal static string Ruta => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AOUpdate", "iconos.json");
        private sealed class Estado
        {
            internal Icon Original;
            internal Icon Personalizado;
        }
        private static readonly ConditionalWeakTable<Form, Estado> Estados = new();

        internal static void Registrar(Form formulario)
        {
            void CargarPreferencias(object sender, EventArgs e)
            {
                if (LicenseManager.UsageMode != LicenseUsageMode.Designtime && !formulario.IsDisposed)
                    Aplicar(formulario, PreferenciasIconos.Cargar(Ruta));
            }
            formulario.Load += CargarPreferencias;
            formulario.Shown += CargarPreferencias;
        }

        internal static void Aplicar(Form formulario, Dictionary<string, string> preferencias)
        {
            if (formulario.IsDisposed || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            IconosBotonesSecundarios.Aplicar(formulario, preferencias);
            if (!formulario.TopLevel) return;
            string tipo = formulario.GetType().Name;
            if (!DestinosIconos.Ventanas.Any(v => v.Tipo == tipo)) return;
            var estado = Estados.GetValue(formulario, f =>
            {
                var nuevo = new Estado { Original = f.Icon };
                f.Disposed += (_, _) => { nuevo.Personalizado?.Dispose(); Estados.Remove(f); };
                return nuevo;
            });
            Icon candidato = null;
            if (preferencias.TryGetValue(DestinosIconos.IdVentana(tipo), out var clave))
                candidato = FrmGestorIconos.IconoRecurso(clave);
            if (estado.Personalizado == null && candidato == null) return;
            formulario.Icon = candidato ?? estado.Original;
            estado.Personalizado?.Dispose();
            estado.Personalizado = candidato;
        }

        internal static Bitmap ImagenOriginal(DestinosIconos.Ventana ventana)
        {
            if (ventana.Recurso != null) return FrmGestorIconos.ImagenRecurso(ventana.Recurso);
            // Configuración conserva su icono específico del diseñador.
            if (ventana.Tipo == nameof(FrmConfiguracion))
            {
                var recursos = new ComponentResourceManager(typeof(FrmConfiguracion));
                if (recursos.GetObject("$this.Icon") is Icon icono) return icono.ToBitmap();
            }
            return null;
        }
    }
}
