using AOUpdate.Core;
using System;
using System.IO;
using Xunit;

namespace AOUpdate.Tests
{
    public class JiraCredentialStoreTests
    {
        [Fact]
        public void ValidarNormalizaSitioCorreoYClave()
        {
            var datos = JiraCredentialStore.Validar(new JiraCredentialStore.Datos(
                "https://empresa.atlassian.net/", " usuario@ejemplo.com ", " token-ejemplo ", " ao-1 "));
            Assert.Equal("https://empresa.atlassian.net", datos.Sitio);
            Assert.Equal("usuario@ejemplo.com", datos.Correo);
            Assert.Equal("token-ejemplo", datos.Token);
            Assert.Equal("AO-1", datos.Clave);
        }

        [Theory]
        [InlineData("http://empresa.atlassian.net", "user@ejemplo.com", "token")]
        [InlineData("https://empresa.atlassian.net.evil.com", "user@ejemplo.com", "token")]
        [InlineData("https://empresa.atlassian.net", "no-es-email", "token")]
        [InlineData("https://empresa.atlassian.net", "user@ejemplo.com", "")]
        public void RechazaDatosInvalidos(string sitio, string correo, string token)
            => Assert.Throws<ArgumentException>(() => JiraCredentialStore.Validar(
                new JiraCredentialStore.Datos(sitio, correo, token, "AO-1")));

        [Fact]
        public void CargaVaciaNoCreaFichero()
        {
            string ruta = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".dat");
            var store = new JiraCredentialStore(ruta);
            Assert.Null(store.Cargar());
            Assert.False(File.Exists(ruta));
        }

        [Fact]
        public void GuardarCargarYEliminarCifraTodoElContenidoEnWindows()
        {
            if (!OperatingSystem.IsWindows()) return;
            string carpeta = Path.Combine(Path.GetTempPath(), "AOUpdateTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(carpeta);
            try
            {
                string ruta = Path.Combine(carpeta, "jira.dat");
                var store = new JiraCredentialStore(ruta);
                var datos = new JiraCredentialStore.Datos("https://empresa.atlassian.net", "usuario@ejemplo.com", "TOKEN-SECRETO-TEST", "AO-1");
                store.Guardar(datos);
                var bytes = File.ReadAllBytes(ruta);
                string contenido = Convert.ToBase64String(bytes);
                Assert.DoesNotContain("TOKEN-SECRETO-TEST", System.Text.Encoding.UTF8.GetString(bytes));
                Assert.DoesNotContain("usuario@ejemplo.com", System.Text.Encoding.UTF8.GetString(bytes));
                Assert.NotEmpty(contenido);
                Assert.Equal(datos, store.Cargar());
                store.Eliminar();
                Assert.False(File.Exists(ruta));
                Assert.Null(store.Cargar());
            }
            finally { Directory.Delete(carpeta, recursive: true); }
        }
    }
}
