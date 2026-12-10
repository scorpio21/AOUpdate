# Fuentes editables del manual CHM

Fase 2.3.5.3. El CHM compilado por el usuario y validado visualmente está en `Manual/AOUpdate.chm`. Para regenerarlo en Windows con HTML Help Workshop instalado:

```powershell
cd docs/ManualCHM
& "C:\Program Files (x86)\HTML Help Workshop\hhc.exe" .\AOUpdate.hhp
Copy-Item .\AOUpdate.chm ..\..\Manual\AOUpdate.chm
```

Comprueba que no hay errores ni advertencias; valida contenido, índice, búsqueda, iconos, enlaces y F1. El BMP externo se instala en `%systemroot%\AOUpdateMenu_v1010.bmp` mediante Inno Setup; la versión portable no escribe en Windows y utiliza los iconos que el visor pueda mostrar sin esa instalación. Los tres archivos de `Manual/` se incluyen en build y publish. No se requiere compilador en los equipos de usuarios. Si falla la apertura del CHM o falta, se muestra el manual de texto integrado. El icono de título se aplica desde C# al visor nativo. No se promete que el visor nativo adopte el tema oscuro de AOUpdate.
