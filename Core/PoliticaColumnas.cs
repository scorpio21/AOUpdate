using System;

namespace AOUpdate.Core
{
    // Política independiente de WinForms; todos los valores de entrada están en píxeles.
    internal static class PoliticaColumnas
    {
        // HDN_ENDTRACK y HDN_DIVIDERDBLCLICK (ANSI y Unicode). Las notificaciones
        // ITEMCHANGED/ITEMCHANGING también se producen en ajustes programáticos.
        internal static bool EsCambioManualCabecera(int codigo) => codigo is -307 or -327 or -305 or -325;

        // Límite optativo por columna, en unidades lógicas de 96 DPI. No afecta al ancho manual.
        internal static int LimiteAutomatico(int indice, int columnaLimitada, int maximoColumna) =>
            indice == columnaLimitada ? Math.Clamp(maximoColumna, 1, 1400) : 1400;

        internal static int Contenido(int medido, int margen, int maximo)
        {
            // Una ruta o mensaje excepcionalmente largo no debe crear una columna gigante.
            return (int)Math.Clamp((long)Math.Max(0, medido) + Math.Max(0, margen), 1L, Math.Max(1, maximo));
        }

        internal static int Relleno(int contenido, int disponible, long otrasColumnas)
        {
            // Nunca comprimir el texto para que quepa: dejar disponible el scroll horizontal.
            return (int)Math.Min(int.MaxValue, Math.Max((long)Math.Max(1, contenido), (long)disponible - Math.Max(0L, otrasColumnas)));
        }
    }
}
