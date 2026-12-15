using System;

namespace AOUpdate.Core;

internal static class ManualChmTemas
{
    // Solo nombres de páginas locales conocidos: nunca se interpretan rutas externas.
    internal static string ParaFormulario(string tipo) => tipo switch
    {
        "FrmMensajeCommit" or "FrmConsolaFlotante" => "cap02.htm",
        "FrmTags" or "FrmStash" or "FrmDiff" or "FrmSelectorRama" or "FrmResolverConflictos" or "FrmGraficoCommits" => "cap03.htm",
        "FrmCrearRepoGitHub" or "FrmPublicarProyecto" or "FrmPrimerCommitProyecto" or "FrmGitHubLabels" or "FrmBitbucketRepos" => "cap04.htm",
        "FrmSolicitudesRevision" or "FrmDetalleRevision" or "FrmPublicarRevision" or "FrmGitHubIssues" or "FrmIssueEditor" or "FrmIssueGestion" or "FrmIssueComentarios" or "FrmBitbucketPullRequests" or "FrmConsultaJira" or "FrmGestionJira" or "FrmIncidenciasJira" or "FrmCrearJira" or "FrmEditarJira" or "FrmDetalleJira" or "FrmComentariosJira" or "FrmAdjuntosJira" or "FrmConfirmacionJira" => "cap05.htm",
        "FrmGitHubActions" or "FrmGitHubActionsPreview" or "FrmGitHubActionsProgress" or "FrmGitHubReleasesTags" or "FrmGitHubReleaseEditor" => "cap06.htm",
        "FrmAnalizadorCodigo" or "FrmVisorCodigo" or "FrmVistaPreviaCorreccion" => "cap07.htm",
        "FrmGestorIconos" or "FrmEditorTema" or "FrmPlugins" or "FrmEstadisticas" or "FrmAuditoria" => "cap08.htm",
        "FrmConfiguracion" or "FrmBitbucketConfiguracion" or "FrmGitLab" => "cap09.htm",
        "FrmAcercaDe" or "FrmActualizacion" or "FrmErrorGit" or "FrmDialogoTematico" => "cap10.htm",
        _ => "index.htm"
    };
}
