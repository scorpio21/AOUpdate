using System;

namespace AOUpdate.Core
{
    // Política independiente de WinForms para un diseño seguro incluso con DPI y ventanas pequeñas.
    public static class RepositoryLayoutPolicy
    {
        public const int DefaultSidebarWidth = 187;
        public const int MinSidebarWidth = 170;
        public const int MaxSidebarWidth = 400;
        public const int MinContentWidth = 480;
        public const int LeftMargin = 17;
        public const int RightMargin = 23;
        public const int GripWidth = 6;
        public const int GripGap = 2;

        public static int ClampSidebarWidth(int requested, int clientWidth)
        {
            int maximum = Math.Min(MaxSidebarWidth,
                clientWidth - LeftMargin - RightMargin - GripWidth - GripGap - MinContentWidth);
            return Math.Max(MinSidebarWidth, Math.Min(requested, Math.Max(MinSidebarWidth, maximum)));
        }

        public static int ContentLeft(int sidebarWidth) => LeftMargin + sidebarWidth + GripWidth + GripGap;

        public static int ContentWidth(int clientWidth, int sidebarWidth) =>
            Math.Max(1, clientWidth - ContentLeft(sidebarWidth) - RightMargin);
    }
}
