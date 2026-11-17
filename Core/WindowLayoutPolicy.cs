using System;
using System.Drawing;

namespace AOUpdate.Core
{
    // Lógica pura: mantiene las ventanas dentro del área de trabajo incluso si cambia el monitor.
    public static class WindowLayoutPolicy
    {
        public const int DefaultMainWidth = 1040;
        public const int DefaultMainHeight = 650;
        public const int MinMainWidth = 900;
        public const int MinMainHeight = 570;

        public static Rectangle RestoreBounds(int x, int y, int width, int height,
            Rectangle workArea, int minimumWidth, int minimumHeight, bool saved)
        {
            if (workArea.Width <= 0 || workArea.Height <= 0)
                throw new ArgumentOutOfRangeException(nameof(workArea));

            var w = Math.Clamp(width, Math.Min(minimumWidth, workArea.Width), workArea.Width);
            var h = Math.Clamp(height, Math.Min(minimumHeight, workArea.Height), workArea.Height);
            int left = saved ? Math.Clamp(x, workArea.Left, workArea.Right - w)
                             : workArea.Left + (workArea.Width - w) / 2;
            int top = saved ? Math.Clamp(y, workArea.Top, workArea.Bottom - h)
                            : workArea.Top + (workArea.Height - h) / 2;
            return new Rectangle(left, top, w, h);
        }
    }
}
