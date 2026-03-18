# AOUpdate v1.0

Aplicación WinForms (.NET 8.0) para gestionar repositorios Git desde una interfaz gráfica amigable en Windows.

# 🚀 Captura de la aplicación

<p align="center">
  <img src="img/menu.png" alt="Captura de la aplicación" width="400" />
</p>

## 🚀 Características principales

### Gestión Git completa

- **Actualizar repositorio** (`git pull`)
- **Comprobar estado** y cambios locales (`git status --porcelain`)
- **Subir cambios** con commit automático (`git add .`, `git commit`, `git push`)
- **Sincronización con origin**: ver si estás adelantado/atrasado
- **Cambiar de rama** (`git checkout`) con selector visual
- **Ver commits locales** respecto a `origin/main`
- **Ver commits recientes** (últimos 10 commits del historial)
- **Descartar cambios locales** (`git restore .` y `git clean -fd`)

### Creación de repositorios GitHub

- **Crear repositorio** en tu usuario de GitHub directamente desde la app
- **Inicializar Git** en cualquier carpeta local
- **Commit inicial** y `push` automático a GitHub
- **Visibilidad configurable**: público o privado
- **Token seguro**: cifrado AES-256 + PBKDF2 con almacenamiento local opcional

### Interfaz y usabilidad

- **Modo claro/oscuro** para mayor comodidad
- **Iconos modernos** opcionales
- **Logs integrados** con limpieza automática
- **Acceso rápido** a carpetas y GitHub
- **Configuración persistente** en JSON

### Seguridad

- **Token PAT cifrado** con AES-256-CBC
- **PBKDF2** con 100.000 iteraciones y salt aleatorio
- **Clave derivada del SID de Windows** (no portable entre máquinas)
- **Almacenamiento local seguro** (`Json/configGIT.json` excluido del repo)

## 📋 Requisitos

- Windows 10/11 (x64)
- .NET 8.0 Runtime (incluido en la versión portable)
- Git instalado y disponible en `PATH`
- Token Personal de Acceso (PAT) de GitHub para crear repositorios

## ⚙️ Configuración

La aplicación guarda configuración en la carpeta `Json/`:
- `Json/config.json`: ruta del repositorio y preferencias
- `Json/configGIT.json`: token cifrado (solo si marcas "Recordar token")

## 🚀 Instalación

### Opción 1: Instalador (recomendado)
1. Descarga `AOUpdate_1.0_Setup.exe` desde la [última release](https://github.com/scorpio21/AOUpdate/releases)
2. Ejecuta como administrador
3. Sigue el asistente de instalación

### Opción 2: Portable

1. Descarga `AOUpdate_1.0_Portable.zip`
2. Extrae en la carpeta deseada
3. Ejecuta `AOUpdate.exe`

## 🔧 Uso

### Operaciones básicas
1. **Configurar ruta**: `Archivo → Elegir ruta del repo`
2. **Actualizar**: `Git → Actualizar`
3. **Comprobar estado**: `Git → Comprobar cambios`
4. **Subir cambios**: `Git → Subir Cambios`
5. **Ver commits recientes**: `Git → Ver Commits Recientes`
6. **Cambiar rama**: `Git → Cambiar de rama`

### Subir cambios al repositorio

1. `Git → Subir Cambios`
2. La aplicación comprobará si hay cambios locales
3. Si hay cambios, te pedirá un mensaje para el commit
4. Ejecutará automáticamente: `git add .`, `git commit -m "tu mensaje"`, `git push`
5. Espera a que se complete el proceso

### Crear repositorio GitHub

1. `Git → Crear repo en GitHub...`
2. Introduce nombre del repositorio
3. Pega tu token PAT de GitHub
4. Elige visibilidad (público/privado)
5. Marca "Recordar token" si quieres guardarlo cifrado
6. Selecciona la carpeta a subir
7. Confirma y espera a que se complete

### Personalización

- **Modo visual**: `Ver → Modo claro/oscuro`
- **Iconos**: `Ver → Iconos modernos`
- **Logs**: `Ver → Ver logs` / `Limpiar logs`

## 🔒 Seguridad del token

- **¿Qué token necesito?**: Un Personal Access Token (PAT) de GitHub con permisos `repo`
- **¿Dónde se guarda?**: Cifrado en `Json/configGIT.json` (local, no se sube a GitHub)
- **¿Es seguro?**: Sí, usa AES-256 + PBKDF2 con clave derivada de tu usuario de Windows
- **¿Puedo moverlo a otra PC?**: No, el cifrado es específico de la máquina y usuario

## 🏗️ Desarrollo

### Compilar desde código fuente

```powershell
# Clonar repositorio
git clone https://github.com/scorpio21/AOUpdate.git
cd AOUpdate

# Compilar
dotnet build -c Release

# Publicar single-file
dotnet publish AOUpdate.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:PublishTrimmed=false -o publish/win-x64-singlefile
```

### Generar instalador

```powershell
# Requiere Inno Setup 6
& "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" /Sspawn=0 /V=1 /O"$pwd\publish" "$pwd\installer.iss"
```

## 📁 Estructura del proyecto

```text
AOUpdate/
├── Forms/
│   ├── FrmAOgodot/           # Parciales del formulario principal
│   │   ├── FrmAOgodot.Git.cs # Operaciones Git
│   │   ├── FrmAOgodot.Menu.cs # Menús
│   │   ├── FrmAOgodot.Logging.cs # Logs
│   │   ├── FrmAOgodot.Config.cs # Configuración
│   │   ├── FrmAOgodot.FileSystem.cs # Sistema de archivos
│   │   └── FrmAOgodot.Apariencia.cs # Temas visuales
│   ├── FrmAOgodot.cs/.Designer.cs # Formulario principal
│   └── FrmConfiguracion.cs/.Designer.cs # Diálogo de configuración
├── Core/
│   ├── Configuracion.cs      # Configuración general
│   └── ConfigGit.cs         # Gestión segura de tokens
├── img/                     # Recursos visuales
├── .github/workflows/       # GitHub Actions
├── installer.iss            # Script de Inno Setup
├── Guia_Compilacion_Instalador.txt
└── CHANGELOG.md
```

## 🤝 Contribuir

1. Fork del repositorio
2. Crear rama de feature (`git checkout -b feature/nueva-funcionalidad`)
3. Commit de cambios (`git commit -m 'Add feature'`)
4. Push a la rama (`git push origin feature/nueva-funcionalidad`)
5. Pull Request

## 📄 Licencia

Este proyecto está bajo licencia MIT. Ver [LICENSE](LICENSE) para más detalles.

## 📞 Soporte

- **Issues**: [GitHub Issues](https://github.com/scorpio21/AOUpdate/issues)
- **Discusiones**: [GitHub Discussions](https://github.com/scorpio21/AOUpdate/discussions)

---

**AOUpdate v1.0** - Tu herramienta Git para Windows 🚀
