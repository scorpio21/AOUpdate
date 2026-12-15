using System;
using System.Windows.Forms;

namespace AOUpdate
{
    /// <summary>
    /// Navegación entre los formularios de revisión sin destruir su estado.
    /// La ventana anterior vuelve incluso si la hija falla al abrirse.
    /// </summary>
    internal static class ReviewNavigation
    {
        internal static DialogResult Mostrar(Form anterior, Form siguiente)
        {
            if (anterior == null) throw new ArgumentNullException(nameof(anterior));
            if (siguiente == null) throw new ArgumentNullException(nameof(siguiente));
            bool estabaVisible = anterior.Visible;
            if (estabaVisible)
            {
                anterior.Hide();
                // Issue #45: la siguiente hereda el botón de la barra de tareas de la anterior oculta,
                // aunque esté diseñada como diálogo (ShowInTaskbar = false). Si la anterior no tenía
                // botón (diálogo interno sobre una ventana visible), no se añade otro.
                if (anterior.ShowInTaskbar) siguiente.ShowInTaskbar = true;
            }
            try
            {
                // Sin propietario oculto: garantiza que la hija pueda recibir foco.
                siguiente.StartPosition = FormStartPosition.CenterScreen;
                return siguiente.ShowDialog();
            }
            finally
            {
                if (estabaVisible && !anterior.IsDisposed && !anterior.Disposing)
                {
                    anterior.Show();
                    anterior.Activate();
                }
            }
        }
    }
}
