#nullable enable
using System;
using AOUpdate.Core;
using Xunit;

public class TokenExpiryReminderTests
{
    private static readonly DateTimeOffset Ahora =
        new DateTimeOffset(2026, 11, 23, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void NoAvisaDosVecesDelMismoVencimiento()
    {
        var recordatorio = new TokenExpiryReminder();
        Assert.NotNull(recordatorio.ObtenerAviso(Ahora.AddDays(2), Ahora));
        Assert.Null(recordatorio.ObtenerAviso(Ahora.AddDays(2), Ahora));
    }

    [Fact]
    public void PermiteOtroAvisoSiCambiaLaFecha()
    {
        var recordatorio = new TokenExpiryReminder();
        Assert.NotNull(recordatorio.ObtenerAviso(Ahora.AddDays(2), Ahora));
        Assert.NotNull(recordatorio.ObtenerAviso(Ahora.AddDays(3), Ahora));
    }

    [Fact]
    public void ReiniciarPermiteAvisarDeNuevo()
    {
        var recordatorio = new TokenExpiryReminder();
        Assert.NotNull(recordatorio.ObtenerAviso(Ahora, Ahora));
        recordatorio.Reiniciar();
        Assert.NotNull(recordatorio.ObtenerAviso(Ahora, Ahora));
    }

    [Fact]
    public void SinFechaNiVentanaDeAvisoNoBloqueaAvisosPosteriores()
    {
        var recordatorio = new TokenExpiryReminder();
        Assert.Null(recordatorio.ObtenerAviso(null, Ahora));
        Assert.Null(recordatorio.ObtenerAviso(Ahora.AddDays(20), Ahora));
        Assert.NotNull(recordatorio.ObtenerAviso(Ahora.AddDays(12), Ahora));
    }

    [Fact]
    public void FechasEquivalentesEnDistintasZonasNoRepitenElAviso()
    {
        var recordatorio = new TokenExpiryReminder();
        var fecha = Ahora.AddDays(1);
        Assert.NotNull(recordatorio.ObtenerAviso(fecha, Ahora));
        Assert.Null(recordatorio.ObtenerAviso(fecha.ToOffset(TimeSpan.FromHours(2)), Ahora));
    }
}
