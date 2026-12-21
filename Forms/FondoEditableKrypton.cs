using Krypton.Toolkit;
using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AOUpdate
{
    // El cuadro de edición nativo de un KryptonComboBox editable (DropDown) desactivado se pinta con el
    // color de sistema, un blanco que rompe el tema oscuro aunque Krypton tenga la paleta oscura. Se le
    // da el color de la tarjeta respondiendo a WM_CTLCOLORSTATIC/EDIT en el ComboBox interno. Solo en
    // oscuro; en claro se desengancha y queda el dibujo normal.
    internal sealed class FondoEditableKrypton : NativeWindow
    {
        private const int WM_CTLCOLOREDIT = 0x0133, WM_CTLCOLORSTATIC = 0x0138;
        private static readonly ConditionalWeakTable<KryptonComboBox, FondoEditableKrypton> Instancias = new();

        [DllImport("gdi32.dll")] private static extern int SetBkColor(IntPtr dc, int color);
        [DllImport("gdi32.dll")] private static extern int SetTextColor(IntPtr dc, int color);
        [DllImport("gdi32.dll")] private static extern IntPtr CreateSolidBrush(int color);
        [DllImport("gdi32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool DeleteObject(IntPtr objeto);

        private readonly KryptonComboBox krypton;
        private bool activo;
        private Color fondo, textoActivo, textoInactivo;
        private IntPtr pincel;

        private FondoEditableKrypton(KryptonComboBox krypton)
        {
            this.krypton = krypton;
            var interno = krypton.ComboBox;
            interno.HandleCreated += (_, _) => Conectar();
            interno.HandleDestroyed += (_, _) => ReleaseHandle();
            krypton.Disposed += (_, _) => { ReleaseHandle(); LiberarPincel(); };
        }

        internal static void Aplicar(KryptonComboBox combo, bool oscuro, Color fondo, Color textoActivo, Color textoInactivo)
        {
            if (oscuro && combo.DropDownStyle == ComboBoxStyle.DropDown)
            {
                var estado = Instancias.GetValue(combo, c => new FondoEditableKrypton(c));
                estado.activo = true;
                estado.fondo = fondo; estado.textoActivo = textoActivo; estado.textoInactivo = textoInactivo;
                estado.LiberarPincel();
                estado.pincel = CreateSolidBrush(ColorTranslator.ToWin32(fondo));
                estado.Conectar();
            }
            else if (Instancias.TryGetValue(combo, out var existente))
            {
                existente.activo = false;
                existente.ReleaseHandle();
                existente.LiberarPincel();
            }
        }

        private void Conectar()
        {
            ReleaseHandle();
            if (activo && krypton.ComboBox.IsHandleCreated) AssignHandle(krypton.ComboBox.Handle);
        }

        private void LiberarPincel()
        {
            if (pincel == IntPtr.Zero) return;
            DeleteObject(pincel);
            pincel = IntPtr.Zero;
        }

        protected override void WndProc(ref Message m)
        {
            if (activo && pincel != IntPtr.Zero && (m.Msg == WM_CTLCOLORSTATIC || m.Msg == WM_CTLCOLOREDIT) && !SystemInformation.HighContrast)
            {
                SetBkColor(m.WParam, ColorTranslator.ToWin32(fondo));
                SetTextColor(m.WParam, ColorTranslator.ToWin32(krypton.Enabled ? textoActivo : textoInactivo));
                m.Result = pincel;
                return;
            }
            base.WndProc(ref m);
        }
    }
}
