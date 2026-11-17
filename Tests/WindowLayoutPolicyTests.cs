using System;
using System.Drawing;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests
{
    public class WindowLayoutPolicyTests
    {
        private static readonly Rectangle Area = new Rectangle(100, 80, 1600, 900);

        [Fact] public void ConservaPosicionValida() =>
            Assert.Equal(new Rectangle(160, 120, 1000, 650), WindowLayoutPolicy.RestoreBounds(160, 120, 1000, 650, Area, 900, 570, true));
        [Fact] public void ReubicaVentanaDeMonitorDesconectado() =>
            Assert.Equal(new Point(700, 330), WindowLayoutPolicy.RestoreBounds(5000, 5000, 1000, 650, Area, 900, 570, true).Location);
        [Fact] public void LimitaVentanaExcesiva() =>
            Assert.Equal(new Size(1600, 900), WindowLayoutPolicy.RestoreBounds(0, 0, 2000, 2000, Area, 900, 570, true).Size);
        [Fact] public void RespetaAnchoMinimo() =>
            Assert.Equal(900, WindowLayoutPolicy.RestoreBounds(100, 80, 300, 700, Area, 900, 570, true).Width);
        [Fact] public void RespetaAltoMinimo() =>
            Assert.Equal(570, WindowLayoutPolicy.RestoreBounds(100, 80, 1000, 200, Area, 900, 570, true).Height);
        [Fact] public void CentraSinPosicionGuardada() =>
            Assert.Equal(new Point(400, 205), WindowLayoutPolicy.RestoreBounds(0, 0, 1000, 650, Area, 900, 570, false).Location);
        [Fact] public void PantallaPequenaPermiteReducirMinimos() =>
            Assert.Equal(new Size(350, 220), WindowLayoutPolicy.RestoreBounds(0, 0, 1000, 650, new Rectangle(0, 0, 350, 220), 900, 570, false).Size);
        [Fact] public void CoordenadasNegativasValenEnMonitorSecundario() =>
            Assert.Equal(new Point(-1400, 50), WindowLayoutPolicy.RestoreBounds(-1400, 50, 900, 600, new Rectangle(-1600, 0, 1600, 900), 900, 570, true).Location);
        [Fact] public void AnchoPosicionSeLimitaAlBordeDerecho() =>
            Assert.Equal(700, WindowLayoutPolicy.RestoreBounds(1550, 150, 1000, 650, Area, 900, 570, true).X);
        [Fact] public void RechazaAreaInvalida() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => WindowLayoutPolicy.RestoreBounds(0, 0, 100, 100, Rectangle.Empty, 50, 50, true));
    }
}
