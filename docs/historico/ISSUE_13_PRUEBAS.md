# Issue #13 — primera fase de pruebas automatizadas

- Se añade `Tests/AOUpdate.Tests.csproj` con xUnit.
- Se extrae a `Core/GitOutputParser.cs` el análisis de `git rev-list --left-right --count`, evitando `int.Parse()` y fallos por una salida inesperada.
- Se prueban 5 salidas válidas, 9 inválidas y 6 estados de cambios locales.
- Proyecto de pruebas independiente de WinForms. Se enlaza el mismo archivo del parser para probar código de producción, sin abrir ventanas.
- En `AOUpdate.csproj` se excluye `Tests/**/*.cs` de la compilación de la aplicación.
- Los formularios `.Designer.cs` no se han modificado.

Para ejecutar en Visual Studio 2022: **Prueba → Ejecutar todas las pruebas**.

O desde PowerShell:

```powershell
dotnet restore AOUpdate.sln
dotnet test AOUpdate.sln -c Debug
```

**Nota:** no se han ejecutado las pruebas aquí (sin SDK .NET). Comprueba restauración NuGet y compilación en Windows antes de cerrar el issue #13.

## Segunda fase — pruebas de integración Git (6 casos nuevos)

- Commit con archivo preparado: resultado correcto y mensaje registrado.
- Commit sin cambios: error y SHA original intacto.
- Push hacia remoto bare local: coincide el SHA de la rama.
- Push sin remoto: código de error.
- `git status --porcelain`: detecta archivos modificados y sin seguimiento.
- `rev-list --left-right --count`: detecta un commit local por delante.

Se utilizan carpetas temporales y remotos locales: **no hay conexión a GitHub**.
Requiere Git para Windows en el PATH. Se espera un total de **26 casos** (20 anteriores + 6 nuevos).
Las pruebas pueden tardar unos segundos más que las pruebas de parser.
No se modificaron formularios ni archivos `.Designer.cs`.
No se ejecutó `dotnet test` aquí, por ausencia del SDK .NET.
