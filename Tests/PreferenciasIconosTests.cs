using System;
using System.IO;
using System.Collections.Generic;
using AOUpdate.Core;
using Xunit;

public class PreferenciasIconosTests
{
    [Fact] public void GuardaAsignacionesIndependientes()
    {
        var dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N")); var ruta = Path.Combine(dir,"iconos.json");
        try { PreferenciasIconos.Guardar(ruta,new() { ["menu1"]="IconoPrincipalVentana", ["menu2"]="IconoCommitPushVentana" }); var datos = PreferenciasIconos.Cargar(ruta); datos.Remove("menu1"); PreferenciasIconos.Guardar(ruta,datos); var final = PreferenciasIconos.Cargar(ruta); Assert.Single(final); Assert.Equal("IconoCommitPushVentana",final["menu2"]); }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir,true); }
    }
    [Fact] public void ArchivoAusenteDevuelveVacio() => Assert.Empty(PreferenciasIconos.Cargar(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"),"iconos.json")));
    [Fact] public void JsonInvalidoDevuelveVacio()
    {
        var ruta = Path.GetTempFileName(); try { File.WriteAllText(ruta,"{"); Assert.Empty(PreferenciasIconos.Cargar(ruta)); } finally { File.Delete(ruta); }
    }
}
