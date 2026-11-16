# AOUpdate 1.0.2 — revisión de mantenimiento

## Aplicado
- Invocar Git directamente sin `cmd.exe` en los métodos revisados.
- `ArgumentList` para datos variables (checkout, URL remota y mensaje de commit).
- Guardar tokens mediante Windows DPAPI, con lectura y migración de tokens AES anteriores.
- Configuración y logs bajo `%LOCALAPPDATA%\AOUpdate` (se conserva compatibilidad con `Json/` antiguo).
- Workflow apuntando a `main` y versión predeterminada 1.0.2.
- Enlaces de menú GitHub, versión y documentos actualizados.
- Excluidos del ZIP los binarios intermedios, logs y copias de seguridad.

## Comprobación en Windows (necesaria)
```powershell
dotnet restore
dotnet build AOUpdate.sln -c Release
dotnet run --project AOUpdate.csproj
```

Probar especialmente: configuración antigua, recordar PAT, hacer checkout,
commit con comillas, pull, push, descarte, menú de logs y empaquetado.

## Pendiente
- Pruebas automatizadas (#13), cancelación (#7), diff (#6) y stash (#10).
- Refactorizar el resto de comandos Git al método `EjecutarGit` con argumentos explícitos.
- Mejorar los mensajes de error y el tratamiento de procesos largos/síncronos.
- No se han cerrado issues ni modificado el repositorio remoto.

**Advertencia:** cambios revisados estáticamente; este entorno no dispone de `dotnet` para compilar.
