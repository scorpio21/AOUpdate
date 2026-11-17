using System;
using AOUpdate.Core;
using Xunit;
namespace AOUpdate.Tests
{
    public class PluginActionPolicyTests
    {
        private const string Copiar = "{\"id\":\"copiar-test\",\"nombre\":\"Prueba\",\"accion\":\"copiar_texto\",\"texto\":\"Hola AOUpdate\"}";
        [Fact] public void Copiar_Texto_Valido() => Assert.Equal("Hola AOUpdate", PluginActionPolicy.Preparar(PluginCatalog.Leer(Copiar), "").Valor);
        [Fact] public void Copiar_Texto_No_Necesita_Repo() => Assert.Equal(PluginActionKind.CopiarTexto, PluginActionPolicy.Preparar(PluginCatalog.Leer(Copiar), "").Tipo);
        [Theory]
        [InlineData("cmd")]
        [InlineData("powershell")]
        [InlineData("ejecutar_script")]
        [InlineData("abrir_archivo")]
        public void Acciones_No_Autorizadas_Rechazadas(string accion) => Assert.Throws<ArgumentException>(() => PluginCatalog.Leer(Copiar.Replace("copiar_texto", accion)));
        [Fact] public void Texto_Vacio_Rechazado() => Assert.Throws<ArgumentException>(() => PluginCatalog.Leer(Copiar.Replace("Hola AOUpdate", "")));
        [Fact] public void Texto_Excesivo_Rechazado() => Assert.Throws<ArgumentException>(() => PluginCatalog.Leer(Copiar.Replace("Hola AOUpdate", new string('x',1201))));
        [Fact] public void Texto_Y_Url_No_Pueden_Combinarse() => Assert.Throws<ArgumentException>(() => PluginCatalog.Leer(Copiar.Replace("\"texto\"", "\"url\":\"https://example.com\",\"texto\"")));
        [Fact] public void Ruta_Sin_Repo_Rechazada() => Assert.Throws<ArgumentException>(() => PluginActionPolicy.Preparar(PluginCatalog.Leer("{\"id\":\"ruta-test\",\"nombre\":\"Ruta\",\"accion\":\"copiar_ruta_repo\"}"), ""));
        [Fact] public void Url_Legacy_Sigue_Funcionando() => Assert.Equal(PluginActionKind.AbrirEnlace, PluginActionPolicy.Preparar(PluginCatalog.Leer("{\"id\":\"docs-git\",\"nombre\":\"Docs\",\"url\":\"https://git-scm.com/docs\"}"), "").Tipo);
        [Fact] public void Ruta_No_Admite_Url() => Assert.Throws<ArgumentException>(() => PluginCatalog.Leer("{\"id\":\"ruta-test\",\"nombre\":\"Ruta\",\"accion\":\"copiar_ruta_repo\",\"url\":\"https://example.com\"}"));
    }
}
