using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests
{
    public class GitActivityHistoryTests
    {
        [Fact] public void SepararHistorialPorRepositorio()
        {
            var historial = new GitActivityHistory();
            historial.Guardar("C:/Repo1", new[] { new GitActivityEntry("success", "Todo correcto") });
            historial.Guardar("C:/Repo2", new[] { new GitActivityEntry("error", "Error") });
            Assert.Equal("Todo correcto", historial.Obtener("C:/Repo1")[0].Texto);
            Assert.Equal("Error", historial.Obtener("C:/Repo2")[0].Texto);
        }

        [Fact] public void RestaurarSinHistorialDevuelveVacio()
        {
            Assert.Empty(new GitActivityHistory().Obtener("C:/Nuevo"));
        }

        [Fact] public void GuardarReemplazaLaVistaAnteriorDelMismoRepositorio()
        {
            var historial = new GitActivityHistory();
            historial.Guardar("C:/Repo", new[] { new GitActivityEntry("info", "Antes") });
            historial.Guardar("C:/Repo", new[] { new GitActivityEntry("success", "Después") });
            Assert.Single(historial.Obtener("C:/Repo"));
            Assert.Equal("Después", historial.Obtener("C:/Repo")[0].Texto);
        }

        [Fact] public void RutasNoDistinguenMayusculas()
        {
            var historial = new GitActivityHistory();
            historial.Guardar("C:/Repo", new[] { new GitActivityEntry("info", "Listo") });
            Assert.Equal("Listo", historial.Obtener("c:/repo")[0].Texto);
        }

        [Fact] public void QuitarNoBorraLaActividadDeOtrosRepositorios()
        {
            var historial = new GitActivityHistory();
            historial.Guardar("C:/Uno", new[] { new GitActivityEntry("info", "Uno") });
            historial.Guardar("C:/Dos", new[] { new GitActivityEntry("info", "Dos") });
            historial.Quitar("C:/Uno");
            Assert.Empty(historial.Obtener("C:/Uno"));
            Assert.Single(historial.Obtener("C:/Dos"));
        }

        [Fact] public void ObtenerDevuelveUnaCopia()
        {
            var historial = new GitActivityHistory();
            historial.Guardar("C:/Uno", new[] { new GitActivityEntry("info", "Original") });
            var copia = historial.Obtener("C:/Uno");
            Assert.NotSame(copia, historial.Obtener("C:/Uno"));
        }
    }
}
