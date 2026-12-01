using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    // Mantiene el comportamiento de edición nativo y normaliza únicamente el pegado de texto.
    [ToolboxItem(false)]
    public class TextBoxMensajeCommit : TextBox
    {
        private bool PegarTextoNormalizado()
        {
            if (ReadOnly || DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return false;
            try
            {
                if (!Clipboard.ContainsText()) return false;
                string texto = GitIssueCommitMessage.ParaEditorWindows(Clipboard.GetText());
                if (MaxLength > 0 && TextLength - SelectionLength + texto.Length > MaxLength)
                {
                    // No truncar silenciosamente una descripción.
                    System.Media.SystemSounds.Beep.Play();
                    return true;
                }
                SelectedText = texto;
                return true;
            }
            catch (ExternalException)
            {
                return false;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if ((keyData == (Keys.Control | Keys.V) || keyData == (Keys.Shift | Keys.Insert)) &&
                PegarTextoNormalizado()) return true;
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void WndProc(ref Message m)
        {
            const int WM_PASTE = 0x0302;
            if (m.Msg == WM_PASTE && PegarTextoNormalizado()) return;
            base.WndProc(ref m);
        }
    }
}
