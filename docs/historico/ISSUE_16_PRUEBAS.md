# Issue #16 — Pruebas GitLab

1. Recompilar AOUpdate.sln en Visual Studio 2022.
2. Ejecutar las pruebas (131 pruebas previstas (118 previas + 13 nuevas)).
3. Abrir Git → GitLab — Proyectos... en modo claro y oscuro.
4. Con un token GitLab con ámbito `api`, consultar proyectos de gitlab.com.
5. Crear un proyecto de prueba privado; verificar en GitLab y copiar URL.
6. Probar Cancelar en una operación lenta y cerrar diálogo.
7. Cambiar a un repositorio con remoto GitLab ya configurado y comprobar que Actualizar funciona.
8. Confirmar que no se almacena el token en config.json, logs ni URL.
9. Sin token debe mostrarse un aviso y no cerrarse la ventana.

**Importante:** La API de GitLab necesita conexión y un token real; los tests solo prueban validaciones y parsing, no crean repositorios reales.
