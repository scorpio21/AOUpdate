; Script de Inno Setup para AOUpdate
; Requiere Inno Setup 6.x

#define MyAppName "AOUpdate"
#ifndef MyAppVersion
 #define MyAppVersion "1.0.16"
#endif
#define MyAppPublisher "scorpio21"
#define MyAppExeName "AOUpdate.exe"

; Carpeta de publicación del ejecutable single-file
#define PublishDir "publish\\win-x64-singlefile"

[Setup]
AppId={{A0B2C3D4-E5F6-7890-ABCD-EF1234567890}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={commonpf64}\{#MyAppName}
DefaultGroupName={#MyAppName}
DisableDirPage=no
DisableProgramGroupPage=no
OutputBaseFilename=AOUpdate_{#MyAppVersion}_Setup
OutputDir=.\\publish
Compression=lzma
SolidCompression=yes
WizardStyle=modern
; El inicio posterior lo controla exclusivamente la entrada [Run].
RestartApplications=no
ArchitecturesInstallIn64BitMode=x64os
SetupIconFile=img\\img_frm\\aoupdate.ico

[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\\Spanish.isl"

[Tasks]
Name: "desktopicon"; Description: "Crear icono en el escritorio"; GroupDescription: "Tareas adicionales:"; Flags: unchecked

[Files]
; Archivos de la aplicación (single-file publish)
Source: "{#PublishDir}\\*"; DestDir: "{app}"; Excludes: "Configuracion\*"; Flags: recursesubdirs ignoreversion

; Carpeta img con todas sus subcarpetas y archivos
Source: "img\\*"; DestDir: "{app}\\img"; Flags: recursesubdirs createallsubdirs ignoreversion

; El visor CHM busca la tira externa en %systemroot%; solo el instalador elevado la coloca allí.
Source: "Manual\AOUpdateMenu.bmp"; DestDir: "{win}"; DestName: "AOUpdateMenu_v1010.bmp"; Flags: ignoreversion sharedfile

; README.md
Source: "README.md"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\\{#MyAppName}"; Filename: "{app}\\{#MyAppExeName}"
Name: "{group}\\Desinstalar {#MyAppName}"; Filename: "{uninstallexe}"
Name: "{commondesktop}\\{#MyAppName}"; Filename: "{app}\\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\\{#MyAppExeName}"; Description: "Ejecutar {#MyAppName}"; WorkingDir: "{app}"; Flags: nowait postinstall runasoriginaluser
