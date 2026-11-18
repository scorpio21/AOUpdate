using System;
using System.IO;
using AOUpdate.Core;
using Xunit;

namespace AOUpdate.Tests
{
    public class ThemeProfileStoreTests
    {
        [Fact] public void GuardaYCargaColores()
        {
            string ruta = Path.Combine(Path.GetTempPath(), "ao-temas-" + Guid.NewGuid().ToString("N"));
            try { var store = new ThemeProfileStore(ruta);
                store.Guardar(new ThemeProfile { Nombre = "Prueba", Acento = "#112233", Fondo = "#445566" });
                var leido = store.Obtener("prueba");
                Assert.Equal("#112233", leido.Acento);
                Assert.Equal("#445566", leido.Fondo);
                Assert.Single(new ThemeProfileStore(ruta).Listar()); }
            finally { if (Directory.Exists(ruta)) Directory.Delete(ruta, true); }
        }
        [Fact] public void ReemplazarNoDuplica()
        {
            string ruta = Path.Combine(Path.GetTempPath(), "ao-temas-" + Guid.NewGuid().ToString("N"));
            try { var store = new ThemeProfileStore(ruta);
                store.Guardar(new ThemeProfile { Nombre = "Azul", Acento = "#0000FF" });
                store.Guardar(new ThemeProfile { Nombre = "azul", Acento = "#00FF00" });
                Assert.Single(store.Listar()); Assert.Equal("#00FF00", store.Obtener("AZUL").Acento); }
            finally { if (Directory.Exists(ruta)) Directory.Delete(ruta, true); }
        }
        [Theory]
        [InlineData("")]
        [InlineData("A")]
        [InlineData("../tema")]
        [InlineData("tema:extra")]
        public void RechazaNombresInvalidos(string nombre) => Assert.False(ThemeProfileStore.NombreValido(nombre));
        [Fact] public void EliminarPerfil()
        {
            string ruta = Path.Combine(Path.GetTempPath(), "ao-temas-" + Guid.NewGuid().ToString("N"));
            try { var store = new ThemeProfileStore(ruta);
                store.Guardar(new ThemeProfile { Nombre = "Noche" });
                store.Eliminar("Noche"); Assert.Empty(store.Listar()); }
            finally { if (Directory.Exists(ruta)) Directory.Delete(ruta, true); }
        }
        [Fact] public void ImagenSeCopiaAlPerfil()
        {
            string ruta = Path.Combine(Path.GetTempPath(), "ao-temas-" + Guid.NewGuid().ToString("N"));
            try { Directory.CreateDirectory(ruta);
                string original = Path.Combine(ruta, "original.png"); File.WriteAllBytes(original, new byte[] { 1, 2, 3 });
                var store = new ThemeProfileStore(Path.Combine(ruta, "perfiles"));
                store.Guardar(new ThemeProfile { Nombre = "Foto", Imagen = original });
                string copia = store.Obtener("Foto").Imagen;
                Assert.True(File.Exists(copia)); Assert.NotEqual(original, copia);
                store.Eliminar("Foto"); Assert.False(File.Exists(copia)); }
            finally { if (Directory.Exists(ruta)) Directory.Delete(ruta, true); }
        }
    }
}
