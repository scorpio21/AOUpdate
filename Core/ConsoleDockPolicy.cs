using System;

namespace AOUpdate.Core
{
    /// <summary>Reglas puras para conservar un tamaño útil de la consola desacoplada.</summary>
    public static class ConsoleDockPolicy
    {
        public const int DefaultWidth = 780;
        public const int DefaultHeight = 420;
        public const int MinWidth = 420;
        public const int MinHeight = 250;

        public static int WindowWidth(int requested, int available) =>
            Math.Clamp(requested, Math.Min(MinWidth, Math.Max(1, available)), Math.Max(1, available));

        public static int WindowHeight(int requested, int available) =>
            Math.Clamp(requested, Math.Min(MinHeight, Math.Max(1, available)), Math.Max(1, available));
    }
}
