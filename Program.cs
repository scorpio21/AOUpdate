using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AOUpdate
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                // El aviso de AppData solo se muestra la primera vez, no en cada arranque.
                if (!AOUpdate.Core.RutasConfiguracion.Inicializar() &&
                    AOUpdate.Core.RutasConfiguracion.RegistrarAvisoAppData(AOUpdate.Core.RutasConfiguracion.Directorio))
                    MessageBox.Show("No se puede escribir junto al ejecutable. Se conservará la configuración en AppData local.",
                        "AOUpdate", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is System.IO.IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("No se pudo preparar la configuración. No se iniciará AOUpdate para evitar perder datos.\n" + ex.Message,
                    "AOUpdate", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            using var principal = new FrmAOgodot(args.Length > 0 ? args[0] : null);
            var filtroManual = new ManualChmFiltro(principal.MostrarManual);
            Application.AddMessageFilter(filtroManual);
            try
            {
                Application.Run(principal);
            }
            finally
            {
                Application.RemoveMessageFilter(filtroManual);
                ManualChmViewer.Cerrar();
            }
        }
    }
}
