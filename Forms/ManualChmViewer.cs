using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate;

// El visor utiliza el bucle de mensajes WinForms existente, sin procesos ni scripts.
internal static class ManualChmViewer
{
    private const uint HhDisplayTopic = 0;
    private const uint HhCloseAll = 0x12;
    private const uint WmSetIcon = 0x80;
    private const string Titulo = "AOUpdate — Manual de usuario";
    private static Icon iconoPequeno;
    private static Icon iconoGrande;
    private static IntPtr ventana;

    [DllImport("hhctrl.ocx", EntryPoint = "HtmlHelpW", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern IntPtr HtmlHelp(IntPtr owner, string archivo, uint command, UIntPtr data);
    [DllImport("user32.dll", EntryPoint = "SetWindowTextW", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern bool SetWindowText(IntPtr hwnd, string texto);
    [DllImport("user32.dll", EntryPoint = "SendMessageW", ExactSpelling = true)]
    private static extern IntPtr SendMessage(IntPtr hwnd, uint message, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll")]
    private static extern bool IsWindow(IntPtr hwnd);

    internal static bool Abrir(string tipoFormulario)
    {
        string carpeta = Path.Combine(AppContext.BaseDirectory, "Manual");
        string archivo = Path.Combine(carpeta, "AOUpdate.chm");
        if (!File.Exists(archivo)) return false;
        try
        {
            string tema = ManualChmTemas.ParaFormulario(tipoFormulario);
            ventana = HtmlHelp(IntPtr.Zero, archivo + "::/" + tema + ">main", HhDisplayTopic, UIntPtr.Zero);
            if (ventana == IntPtr.Zero) return false;
            SetWindowText(ventana, Titulo);
            AplicarIconos(carpeta);
            return true;
        }
        catch (DllNotFoundException) { return false; }
        catch (EntryPointNotFoundException) { return false; }
        catch (BadImageFormatException) { return false; }
    }

    private static void AplicarIconos(string carpeta)
    {
        try
        {
            string ruta = Path.Combine(carpeta, "AOUpdate.ico");
            if (iconoPequeno == null)
                iconoPequeno = new Icon(ruta, SystemInformation.SmallIconSize);
            if (iconoGrande == null)
                iconoGrande = new Icon(ruta, SystemInformation.IconSize);
            SendMessage(ventana, WmSetIcon, IntPtr.Zero, iconoPequeno.Handle);
            SendMessage(ventana, WmSetIcon, new IntPtr(1), iconoGrande.Handle);
        }
        catch (IOException) { /* El manual sigue disponible con el icono del sistema. */ }
        catch (UnauthorizedAccessException) { }
        catch (ArgumentException) { }
        catch (ExternalException) { }
    }

    internal static void Cerrar()
    {
        // Mantener los HICON vivos mientras el visor pueda utilizarlos.
        if (ventana != IntPtr.Zero && IsWindow(ventana))
            HtmlHelp(IntPtr.Zero, null, HhCloseAll, UIntPtr.Zero);
        ventana = IntPtr.Zero;
        iconoPequeno?.Dispose();
        iconoGrande?.Dispose();
        iconoPequeno = null;
        iconoGrande = null;
    }
}

internal sealed class ManualChmFiltro : IMessageFilter
{
    private readonly Action<Form> abrir;
    internal ManualChmFiltro(Action<Form> abrir) => this.abrir = abrir;

    public bool PreFilterMessage(ref Message m)
    {
        const int WmKeyDown = 0x100;
        if (m.Msg != WmKeyDown || m.WParam.ToInt64() != (int)Keys.F1 || Control.ModifierKeys != Keys.None)
            return false;
        // No capturar F1 de ventanas nativas del visor u otras aplicaciones.
        var formulario = Control.FromChildHandle(m.HWnd)?.FindForm();
        if (formulario == null || formulario is FrmManual || !formulario.Visible) return false;
        if ((m.LParam.ToInt64() & (1L << 30)) == 0) abrir(formulario);
        return true;
    }
}
