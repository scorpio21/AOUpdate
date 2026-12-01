using System;
using System.Threading;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate;
public partial class FrmGitHubActionsProgress : Form
{
    private int detener;
    private bool terminado;
    private int aceptadas, otras;
    internal bool DetenerSolicitado => Volatile.Read(ref detener) != 0;
    public FrmGitHubActionsProgress() { InitializeComponent(); }
    internal FrmGitHubActionsProgress(string repo, GitHubMaintenancePolicy.Operacion op, int total, bool oscuro) : this()
    {
        Text = op == GitHubMaintenancePolicy.Operacion.BorrarLogs ? "Borrando logs de GitHub Actions" : "Borrando ejecuciones de GitHub Actions";
        lblRepo.Text = repo;
        barraProgreso.Maximum = Math.Max(1, total);
        lblEstadoProgreso.Text = $"Preparando {total} elementos…";
        lblContadores.Text = $"Aceptadas: 0 | Otras: 0 | Pendientes: {total}";
        var icono = FrmGestorIconos.IconoRecurso("IconoRemotoGitHubVentana");
        if (icono != null) { Icon = icono; Disposed += (_, _) => icono.Dispose(); }
        IconosPersonalizadosVentana.Registrar(this);
        TemaConfiguracion.Aplicar(this, oscuro);
        TemaControlesOscuro.Aplicar(this, oscuro);
        var ayuda = new AyudaEmergente(oscuro);
        Disposed += (_, _) => ayuda.Dispose();
        ayuda.SetToolTip(btnCancelar, "Detiene el lote entre operaciones; no deshace los borrados anteriores.");
        btnCancelar.Click += (_, _) => SolicitarDetencion();
        FormClosing += (_, e) => { if (!terminado) { e.Cancel = true; SolicitarDetencion(); } };
    }
    private void SolicitarDetencion()
    {
        Interlocked.Exchange(ref detener, 1);
        btnCancelar.Enabled = false;
        lblEstadoProgreso.Text = "Cancelación solicitada. Esperando la operación en curso…";
    }
    internal void Informar(GitHubActionsCleanup.Progreso avance)
    {
        if (InvokeRequired) { Invoke(new Action(() => Informar(avance))); return; }
        if (avance.Resultado != null)
        {
            if (avance.Resultado.Estado == "Aceptada") aceptadas++; else otras++;
        }
        barraProgreso.Value = Math.Min(barraProgreso.Maximum, avance.Procesadas);
        lblPorcentaje.Text = $"{100 * avance.Procesadas / Math.Max(1, avance.Total)} %";
        lblContadores.Text = $"Aceptadas: {aceptadas} | Otras: {otras} | Pendientes: {avance.Total - avance.Procesadas}";
        if (!DetenerSolicitado)
            lblEstadoProgreso.Text = avance.Resultado == null
                ? $"Procesando {avance.Procesadas + 1} de {avance.Total} · #{avance.Id}"
                : $"Procesadas {avance.Procesadas} de {avance.Total}";
    }
    internal void Terminar() { terminado = true; Close(); }
}
