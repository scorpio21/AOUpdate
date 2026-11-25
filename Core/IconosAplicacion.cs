using System;
using System.Drawing;
using System.IO;

namespace AOUpdate.Core
{
    /// <summary>
    /// Convierte los iconos incrustados como bytes en Resources.resx a Icon.
    /// Los recursos byte[] no requieren resolver tipos System.Drawing en el editor de Visual Studio.
    /// </summary>
    internal static class IconosAplicacion
    {
        internal static Icon Principal => CrearIcono(Properties.Resources.IconoPrincipalVentana);
        internal static Icon CommitPush => CrearIcono(Properties.Resources.IconoCommitPushVentana);
        internal static Icon GestionIssues => CrearIcono(Properties.Resources.IconoGestionIssuesVentana);
        internal static Icon SelectorIssues => CrearIcono(Properties.Resources.IconoSelectorIssuesVentana);
        internal static Icon ComentariosIssue => CrearIcono(Properties.Resources.IconoComentariosIssueVentana);
        internal static Icon AuditoriaGit => CrearIcono(Properties.Resources.IconoAuditoriaGitVentana);
        internal static Icon ConsultaJira => CrearIcono(Properties.Resources.IconoConsultaJiraVentana);
        internal static Icon DetalleJira => CrearIcono((byte[])Properties.Resources.ResourceManager.GetObject("IconoDetalleJiraVentana"));
        internal static Icon EditarJira => CrearIcono((byte[])Properties.Resources.ResourceManager.GetObject("IconoEditarJiraVentana"));
        internal static Icon CrearJira => CrearIcono((byte[])Properties.Resources.ResourceManager.GetObject("IconoCrearJiraVentana"));
        internal static Icon IncidenciasJira => CrearIcono((byte[])Properties.Resources.ResourceManager.GetObject("IconoIncidenciasJiraVentana"));
        internal static Icon GestionJira => CrearIcono(Properties.Resources.IconoGestionJiraVentana);
        internal static Icon AdjuntosJira => CrearIcono((byte[])Properties.Resources.ResourceManager.GetObject("IconoAdjuntosJiraVentana"));
        internal static Icon ComentariosJira => CrearIcono(Properties.Resources.IconoComentariosJiraVentana);
        internal static Icon ConfirmacionJira => CrearIcono((byte[])Properties.Resources.ResourceManager.GetObject("IconoConfirmacionJiraVentana"));


        internal static Icon PublicarProyecto => CrearIcono((byte[])Properties.Resources.ResourceManager.GetObject("IconoPublicarProyectoVentana"));
        internal static Icon PrimerCommitProyecto => CrearIcono((byte[])Properties.Resources.ResourceManager.GetObject("IconoPrimerCommitProyectoVentana"));
        internal static Icon RemotoGitHub => CrearIcono((byte[])Properties.Resources.ResourceManager.GetObject("IconoRemotoGitHubVentana"));

        private static Icon CrearIcono(byte[] datos)
        {
            if (datos == null || datos.Length == 0)
                throw new InvalidOperationException("El recurso de icono está vacío.");

            using var memoria = new MemoryStream(datos, writable: false);
            using var icono = new Icon(memoria);
            return (Icon)icono.Clone();
        }

        internal static Bitmap CrearImagen(byte[] datos)
        {
            if (datos == null || datos.Length == 0)
                throw new InvalidOperationException("El recurso de imagen está vacío.");

            using var memoria = new MemoryStream(datos, writable: false);
            using var imagen = Image.FromStream(memoria);
            return new Bitmap(imagen);
        }
    }
}
