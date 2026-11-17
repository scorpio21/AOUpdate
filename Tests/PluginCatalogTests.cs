using System;
using AOUpdate.Core;
using Xunit;
namespace AOUpdate.Tests
{
    public class PluginCatalogTests
    {
        private const string Valido = "{\"id\":\"doc-git\",\"nombre\":\"Git\",\"descripcion\":\"Guía\",\"url\":\"https://git-scm.com/docs\"}";
        [Fact] public void Permite_Https() => Assert.Equal("doc-git", PluginCatalog.Leer(Valido).Id);
        [Theory]
        [InlineData("http://example.org")]
        [InlineData("file:///etc/passwd")]
        [InlineData("javascript:alert(1)")]
        [InlineData("https://user:pass@example.org")]
        [InlineData("https://localhost/")]
        [InlineData("https://example.org/#fragmento")]
        public void Bloquea_Urls_No_Permitidas(string url) =>
            Assert.Throws<ArgumentException>(() => PluginCatalog.Leer(Valido.Replace("https://git-scm.com/docs", url)));
        [Fact] public void Rechaza_Id_Con_Ruta() =>
            Assert.Throws<ArgumentException>(() => PluginCatalog.Leer(Valido.Replace("doc-git", "../otro")));
        [Fact] public void Rechaza_Json_Invalido() => Assert.Throws<ArgumentException>(() => PluginCatalog.Leer("{"));
        [Fact] public void Rechaza_Archivo_Demasiado_Largo() => Assert.Throws<ArgumentException>(() => PluginCatalog.Leer(new string('a', PluginCatalog.MaxArchivoBytes + 1)));
        [Fact] public void Propiedades_Case_Insensitive() => Assert.Equal("doc-git", PluginCatalog.Leer(Valido.Replace("id", "ID")).Id);
    }
}
