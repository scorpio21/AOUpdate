# Fuentes editables del manual CHM

Fase 2.3.5.3. El CHM compilado por el usuario y validado visualmente está en `Manual/AOUpdate.chm`. Para regenerarlo en Windows con HTML Help Workshop instalado:

```powershell
# Desde la raíz de AOUpdate:
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\CompilarManualChm.ps1
```

El script compila en una carpeta temporal; conserva el CHM anterior si falla la compilación. Se puede indicar `-Compilador` con la ruta de hhc.exe. Las fuentes HTML corresponden a v1.0.15; el binario incluido sigue pendiente de regeneración.

Comprueba que no hay errores ni advertencias; valida contenido, índice, búsqueda, iconos, enlaces y F1. El BMP externo se instala en `%systemroot%\AOUpdateMenu_v1010.bmp` mediante Inno Setup; la versión portable no escribe en Windows y utiliza los iconos que el visor pueda mostrar sin esa instalación. Los tres archivos de `Manual/` se incluyen en build y publish. No se requiere compilador en los equipos de usuarios. Si falla la apertura del CHM o falta, se muestra el manual de texto integrado. El icono de título se aplica desde C# al visor nativo. No se promete que el visor nativo adopte el tema oscuro de AOUpdate.
