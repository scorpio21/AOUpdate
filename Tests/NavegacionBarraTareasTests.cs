using Xunit;

namespace AOUpdate.Tests;

// Issue #45: al ocultar la ventana anterior, la siguiente debe tomar su botón en la barra de tareas.
public class NavegacionBarraTareasTests
{
    private static string Fuente() =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ButtonFixtures", "ReviewNavigation.txt"));

    [Fact]
    public void SiguienteTomaElBotonSoloSiLaAnteriorSeOculta()
    {
        string fuente = Fuente();
        int bloque = fuente.IndexOf("if (estabaVisible)", StringComparison.Ordinal);
        int ocultar = fuente.IndexOf("anterior.Hide();", StringComparison.Ordinal);
        // Solo hereda el botón si la anterior lo tenía: un diálogo interno no genera un segundo botón.
        int boton = fuente.IndexOf("if (anterior.ShowInTaskbar) siguiente.ShowInTaskbar = true;", StringComparison.Ordinal);
        int mostrar = fuente.IndexOf("siguiente.ShowDialog()", StringComparison.Ordinal);

        Assert.True(bloque >= 0 && ocultar > bloque, "La ocultación de la ventana anterior se conserva.");
        Assert.True(boton > ocultar, "La ventana siguiente recibe el botón tras ocultar la anterior.");
        Assert.True(boton < mostrar, "El botón se asigna antes de mostrar la ventana.");
        // Dentro del mismo bloque condicional: si la anterior sigue visible no se duplica el botón.
        Assert.True(fuente.IndexOf('}', ocultar) > boton, "La asignación queda dentro del bloque de la ocultación.");
    }
}
