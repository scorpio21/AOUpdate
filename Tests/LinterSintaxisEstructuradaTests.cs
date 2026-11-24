#nullable enable
using System;
using System.Linq;
using AOUpdate.Core;
using Xunit;

public class LinterSintaxisEstructuradaTests
{
    [Fact]
    public void JsonValidoNoGeneraHallazgos()
    {
        Assert.Empty(LinterSintaxisEstructurada.Analizar("datos.JSON", "{\"a\":[1,true,null]}"));
    }

    [Fact]
    public void JsonInvalidoReportaLineaCorrecta()
    {
        var resultado = LinterSintaxisEstructurada.Analizar("datos.json", "{\n\"a\": 1,\n\"b\": } ");
        var hallazgo = Assert.Single(resultado);
        Assert.Equal("JSON_INVALIDO", hallazgo.Regla);
        Assert.Equal(3, hallazgo.Linea);
    }

    [Fact]
    public void JsonNoPermiteComentariosNiComasFinales()
    {
        Assert.Single(LinterSintaxisEstructurada.Analizar("a.json", "{\"a\":1,}"));
        Assert.Single(LinterSintaxisEstructurada.Analizar("a.json", "{/*comentario*/\"a\":1}"));
    }

    [Fact]
    public void XmlValidoNoGeneraHallazgos()
    {
        Assert.Empty(LinterSintaxisEstructurada.Analizar("a.XML", "<raiz><hijo valor=\"1\"/></raiz>"));
    }

    [Fact]
    public void XmlMalFormadoReportaError()
    {
        var resultado = LinterSintaxisEstructurada.Analizar("a.xml", "<raiz>\n<hijo></raiz>");
        var hallazgo = Assert.Single(resultado);
        Assert.Equal("XML_INVALIDO", hallazgo.Regla);
        Assert.Equal(2, hallazgo.Linea);
    }

    [Fact]
    public void XmlRechazaDtdPorSeguridad()
    {
        var resultado = LinterSintaxisEstructurada.Analizar("a.xml", "<!DOCTYPE raiz [<!ENTITY a 'texto'>]><raiz>&a;</raiz>");
        Assert.Equal("XML_INVALIDO", Assert.Single(resultado).Regla);
    }

    [Fact]
    public void OtrasExtensionesNoSeValidan()
    {
        Assert.Empty(LinterSintaxisEstructurada.Analizar("a.cs", "{ inválido }"));
        Assert.Empty(LinterSintaxisEstructurada.Analizar("a.yml", "{ inválido }"));
    }

    [Fact]
    public void AnalizadorPrincipalIntegraElLinter()
    {
        var hallazgo = Assert.Single(AnalizadorCodigoBasico.AnalizarTexto("datos.json", "{\"a\":}"));
        Assert.Equal("JSON_INVALIDO", hallazgo.Regla);
    }

    [Fact]
    public void ArgumentosNulosSonRechazados()
    {
        Assert.Throws<ArgumentNullException>(() => LinterSintaxisEstructurada.Analizar(null!, "{}"));
        Assert.Throws<ArgumentNullException>(() => LinterSintaxisEstructurada.Analizar("x.json", null!));
    }
}
