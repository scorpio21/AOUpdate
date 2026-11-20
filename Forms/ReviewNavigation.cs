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
            if (estabaVisible) anterior.Hide();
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
