using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using AOUpdate.Core;

namespace AOUpdate
{
    /// <summary>Ajuste en ejecución: mide una vez por lote y conserva el ancho manual durante la sesión.</summary>
    internal static class ColumnasAdaptables
    {
        private static readonly ConditionalWeakTable<ListView, EstadoLista> Listas = new();
        private static readonly ConditionalWeakTable<DataGridView, EstadoTabla> Tablas = new();
        private const TextFormatFlags Formato = TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix;

        internal static void Actualizar(ListView lista, int columnaRelleno = -1, int columnaLimitada = -1, int maximoColumna = 1400)
        {
            if (lista == null || lista.IsDisposed || lista.Disposing || lista.View != View.Details || lista.Columns.Count == 0 ||
                IconosPersonalizadosVentana.EnDisenador(lista)) return;
            var estado = Listas.GetValue(lista, l => new EstadoLista(l));
            estado.ColumnaRelleno = columnaRelleno;
            estado.ColumnaLimitada = columnaLimitada;
            estado.MaximoColumna = maximoColumna;
            estado.Medir();
        }

        internal static void Reajustar(ListView lista)
        {
            if (lista != null && Listas.TryGetValue(lista, out var estado)) estado.Reajustar();
        }

        // La actividad Git añade líneas de una en una; no volver a medir todo el historial por cada mensaje.
        internal static void AnadirFila(ListView lista, ListViewItem fila)
        {
            if (lista == null || lista.IsDisposed || lista.Disposing || lista.View != View.Details || lista.Columns.Count == 0 ||
                IconosPersonalizadosVentana.EnDisenador(lista)) return;
            if (!Listas.TryGetValue(lista, out var estado)) { Actualizar(lista); return; }
            estado.MedirNuevaFila(fila);
        }

        internal static void Actualizar(DataGridView tabla, int columnaRelleno = -1)
        {
            if (tabla == null || tabla.IsDisposed || tabla.Disposing || tabla.Columns.Count == 0 ||
                IconosPersonalizadosVentana.EnDisenador(tabla)) return;
            var estado = Tablas.GetValue(tabla, t => new EstadoTabla(t));
            estado.ColumnaRelleno = columnaRelleno;
            estado.Medir();
        }

        private static int Escala(Control control, int px) => Math.Max(1, (int)Math.Round(px * control.DeviceDpi / 96.0));
        private static int Medida(string texto, Font fuente) => TextRenderer.MeasureText(texto ?? "", fuente,
            new Size(int.MaxValue, int.MaxValue), Formato).Width;

        // El ListView recibe WM_NOTIFY de su cabecera nativa. ColumnWidthChanged también
        // se emite al crear/recrear el handle y al aplicar anchuras programáticas.
        internal sealed class CambiosManualesCabecera : NativeWindow, IDisposable
        {
            private readonly ListView lista;
            private readonly Action<int> registrar;
            private const int WmNotify = 0x004E;
            private const int LvmGetHeader = 0x101F;

            [StructLayout(LayoutKind.Sequential)]
            private struct CabeceraNotificacion
            {
                internal IntPtr Ventana;
                internal UIntPtr Id;
                internal int Codigo;
            }

            [StructLayout(LayoutKind.Sequential)]
            private struct NotificacionCabecera
            {
                internal CabeceraNotificacion Cabecera;
                internal int Columna;
            }

            [DllImport("user32.dll", EntryPoint = "SendMessageW")]
            private static extern IntPtr SendMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam);

            internal CambiosManualesCabecera(ListView lista, Action<int> registrar)
            {
                this.lista = lista;
                this.registrar = registrar;
                lista.HandleCreated += Conectar;
                lista.HandleDestroyed += Desconectar;
                lista.Disposed += AlDisponer;
                if (lista.IsHandleCreated) Conectar(lista, EventArgs.Empty);
            }

            private void Conectar(object sender, EventArgs e)
            {
                if (Handle == IntPtr.Zero && lista.IsHandleCreated) AssignHandle(lista.Handle);
            }

            private void Desconectar(object sender, EventArgs e)
            {
                if (Handle != IntPtr.Zero) ReleaseHandle();
            }

            private void AlDisponer(object sender, EventArgs e) => Dispose();

            protected override void WndProc(ref Message m)
            {
                if (m.Msg == WmNotify && m.LParam != IntPtr.Zero && Handle != IntPtr.Zero)
                {
                    var cabecera = Marshal.PtrToStructure<CabeceraNotificacion>(m.LParam);
                    if (PoliticaColumnas.EsCambioManualCabecera(cabecera.Codigo) &&
                        cabecera.Ventana == SendMessage(Handle, LvmGetHeader, IntPtr.Zero, IntPtr.Zero))
                    {
                        var n = Marshal.PtrToStructure<NotificacionCabecera>(m.LParam);
                        if (n.Columna >= 0 && n.Columna < lista.Columns.Count) registrar(n.Columna);
                    }
                }
                base.WndProc(ref m);
            }

            public void Dispose()
            {
                lista.HandleCreated -= Conectar;
                lista.HandleDestroyed -= Desconectar;
                lista.Disposed -= AlDisponer;
                Desconectar(lista, EventArgs.Empty);
            }
        }

        private sealed class EstadoLista
        {
            private readonly ListView lista;
            private readonly AyudaEmergente ayuda;
            private readonly CambiosManualesCabecera cambiosManuales;
            private readonly Dictionary<ColumnHeader, int> contenidos = new();
            private readonly HashSet<ColumnHeader> manuales = new();
            private bool ajustando;
            internal int ColumnaRelleno { get; set; } = -1;
            internal int ColumnaLimitada { get; set; } = -1;
            internal int MaximoColumna { get; set; } = 1400;

            internal EstadoLista(ListView lista)
            {
                this.lista = lista;
                ayuda = new AyudaEmergente(lista.BackColor.GetBrightness() < 0.5f);
                ayuda.SetToolTipCeldasRecortadas(lista);
                lista.BackColorChanged += (_, _) => ayuda.ModoOscuro = lista.BackColor.GetBrightness() < 0.5f;
                lista.SizeChanged += (_, _) => Aplicar();
                lista.VisibleChanged += (_, _) => { if (lista.Visible) Medir(); };
                lista.HandleCreated += (_, _) => MedirAlCrearHandle();
                lista.FontChanged += (_, _) => Medir();
                lista.DpiChangedAfterParent += (_, _) => Medir();
                cambiosManuales = new CambiosManualesCabecera(lista, indice =>
                {
                    if (!ajustando) manuales.Add(lista.Columns[indice]);
                });
                lista.Disposed += (_, _) => { cambiosManuales.Dispose(); ayuda.Dispose(); Listas.Remove(lista); };
            }

            private void MedirAlCrearHandle()
            {
                if (lista.IsDisposed || lista.Disposing || !lista.IsHandleCreated) return;
                // Esperar a que el control nativo termine de inicializar sus cabeceras.
                lista.BeginInvoke(new Action(() =>
                {
                    if (lista.IsHandleCreated && !lista.IsDisposed && !lista.Disposing) Medir();
                }));
            }

            private int AnchoCelda(ListViewItem fila, int indice)
            {
                if (indice >= fila.SubItems.Count) return 0;
                var celda = fila.SubItems[indice];
                int ancho = Medida(celda.Text, celda.Font ?? lista.Font);
                if (indice == 0)
                {
                    if (lista.SmallImageList != null) ancho += lista.SmallImageList.ImageSize.Width + Escala(lista, 4);
                    if (lista.CheckBoxes) ancho += Escala(lista, 20);
                }
                return ancho;
            }

            private int Limite(ColumnHeader columna) => Escala(lista,
                PoliticaColumnas.LimiteAutomatico(columna.Index, ColumnaLimitada, MaximoColumna));

            internal void Medir()
            {
                if (ajustando || lista.IsDisposed || lista.Disposing || lista.View != View.Details) return;
                contenidos.Clear();
                manuales.RemoveWhere(c => c.ListView != lista);
                foreach (ColumnHeader c in lista.Columns)
                {
                    int ancho = Medida(c.Text, lista.Font);
                    foreach (ListViewItem fila in lista.Items) ancho = Math.Max(ancho, AnchoCelda(fila, c.Index));
                    contenidos[c] = PoliticaColumnas.Contenido(ancho, Escala(lista, 24), Limite(c));
                }
                Aplicar();
            }

            internal void MedirNuevaFila(ListViewItem fila)
            {
                if (lista.Items.Count == 1 || contenidos.Count != lista.Columns.Count) { Medir(); return; }
                foreach (ColumnHeader c in lista.Columns)
                {
                    int ancho = PoliticaColumnas.Contenido(AnchoCelda(fila, c.Index), Escala(lista, 24), Limite(c));
                    contenidos[c] = Math.Max(contenidos.TryGetValue(c, out int anterior) ? anterior : 1, ancho);
                }
                Aplicar();
            }

            internal void Reajustar() => Aplicar();

            private void Aplicar()
            {
                if (ajustando || lista.IsDisposed || lista.Disposing || !lista.IsHandleCreated || lista.ClientSize.Width <= 0 ||
                    lista.View != View.Details || lista.Columns.Count == 0 || contenidos.Count == 0) return;
                ajustando = true;
                try
                {
                    var columnas = lista.Columns.Cast<ColumnHeader>().OrderBy(c => c.DisplayIndex).ToArray();
                    var ultima = columnas.FirstOrDefault(c => c.Index == ColumnaRelleno) ?? columnas[^1];
                    long ocupado = 0;
                    foreach (var c in columnas)
                    {
                        if (c == ultima) continue;
                        if (!manuales.Contains(c) && contenidos.TryGetValue(c, out int ancho) && c.Width != ancho) c.Width = ancho;
                        ocupado += c.Width;
                    }
                    if (!manuales.Contains(ultima) && contenidos.TryGetValue(ultima, out int minimo))
                    {
                        int ancho = PoliticaColumnas.Relleno(minimo, lista.ClientSize.Width - 2, ocupado);
                        if (ultima.Width != ancho) ultima.Width = ancho;
                    }
                }
                finally { ajustando = false; }
            }
        }

        private sealed class EstadoTabla
        {
            private readonly DataGridView tabla;
            private readonly Dictionary<DataGridViewColumn, int> contenidos = new();
            private readonly HashSet<DataGridViewColumn> manuales = new();
            private bool ajustando;
            private bool gestoCabecera;
            internal int ColumnaRelleno { get; set; } = -1;

            internal EstadoTabla(DataGridView tabla)
            {
                this.tabla = tabla;
                tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                foreach (DataGridViewColumn c in tabla.Columns) c.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                tabla.AllowUserToResizeColumns = true;
                tabla.ShowCellToolTips = true;
                tabla.SizeChanged += (_, _) => Aplicar();
                tabla.VisibleChanged += (_, _) => { if (tabla.Visible) Medir(); };
                tabla.FontChanged += (_, _) => Medir();
                tabla.DpiChangedAfterParent += (_, _) => Medir();
                tabla.MouseDown += (_, e) => gestoCabecera = e.Button == MouseButtons.Left &&
                    tabla.HitTest(e.X, e.Y).Type == DataGridViewHitTestType.ColumnHeader;
                tabla.MouseUp += (_, _) => gestoCabecera = false;
                tabla.MouseCaptureChanged += (_, _) => { if (Control.MouseButtons != MouseButtons.Left) gestoCabecera = false; };
                tabla.ColumnWidthChanged += (_, e) =>
                {
                    if (!ajustando && gestoCabecera && (Control.MouseButtons & MouseButtons.Left) != 0)
                        manuales.Add(e.Column);
                };
                tabla.Disposed += (_, _) => Tablas.Remove(tabla);
            }

            internal void Medir()
            {
                if (ajustando || tabla.IsDisposed || tabla.Disposing) return;
                contenidos.Clear();
                manuales.RemoveWhere(c => c.DataGridView != tabla);
                foreach (DataGridViewColumn c in tabla.Columns)
                {
                    if (!c.Visible) continue;
                    int ancho = c.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCells, true);
                    contenidos[c] = Math.Max(c.MinimumWidth, PoliticaColumnas.Contenido(ancho, Escala(tabla, 12), Escala(tabla, 1400)));
                }
                Aplicar();
            }

            private void Aplicar()
            {
                if (ajustando || tabla.IsDisposed || tabla.Disposing || tabla.ClientSize.Width <= 0 || contenidos.Count == 0) return;
                var columnas = tabla.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).OrderBy(c => c.DisplayIndex).ToArray();
                if (columnas.Length == 0) return;
                ajustando = true;
                try
                {
                    var ultima = columnas.FirstOrDefault(c => c.Index == ColumnaRelleno) ?? columnas[^1];
                    long ocupado = 0;
                    foreach (var c in columnas)
                    {
                        if (c == ultima) continue;
                        if (!manuales.Contains(c) && contenidos.TryGetValue(c, out int ancho) && c.Width != ancho) c.Width = ancho;
                        ocupado += c.Width;
                    }
                    int disponible = tabla.ClientSize.Width - 2 - (tabla.RowHeadersVisible ? tabla.RowHeadersWidth : 0);
                    if (tabla.Controls.OfType<VScrollBar>().Any(b => b.Visible)) disponible -= SystemInformation.VerticalScrollBarWidth;
                    if (!manuales.Contains(ultima) && contenidos.TryGetValue(ultima, out int minimo))
                    {
                        int ancho = PoliticaColumnas.Relleno(minimo, disponible, ocupado);
                        if (ultima.Width != ancho) ultima.Width = ancho;
                    }
                }
                finally { ajustando = false; }
            }
        }
    }
}
