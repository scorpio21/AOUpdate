[CmdletBinding()]
param([string]$Compilador = '')

$ErrorActionPreference = 'Stop'
$raiz = Split-Path -Parent $PSScriptRoot
$fuentes = Join-Path $raiz 'docs\ManualCHM'
$destino = Join-Path $raiz 'Manual\AOUpdate.chm'
if (-not $Compilador) {
    $candidatos = @(
        (Join-Path ${env:ProgramFiles(x86)} 'HTML Help Workshop\hhc.exe'),
        (Join-Path $env:ProgramFiles 'HTML Help Workshop\hhc.exe')
    )
    $Compilador = $candidatos | Where-Object { Test-Path -LiteralPath $_ -PathType Leaf } | Select-Object -First 1
    if (-not $Compilador) {
        $comando = Get-Command hhc.exe -ErrorAction SilentlyContinue
        if ($comando) { $Compilador = $comando.Source }
    }
}
if (-not $Compilador -or !(Test-Path -LiteralPath $Compilador -PathType Leaf)) {
    throw 'No se encontró hhc.exe. Instala HTML Help Workshop o indica -Compilador con su ruta.'
}
$Compilador = (Resolve-Path -LiteralPath $Compilador).Path
$temporal = Join-Path ([System.IO.Path]::GetTempPath()) ('AOUpdate-CHM-' + [guid]::NewGuid().ToString('N'))
try {
    New-Item -ItemType Directory -Path $temporal | Out-Null
    Copy-Item -Path (Join-Path $fuentes '*') -Destination $temporal -Recurse -Force
    $salida = Join-Path $temporal 'AOUpdate.chm'
    if (Test-Path -LiteralPath $salida) { Remove-Item -LiteralPath $salida -Force }
    $log = Join-Path $temporal 'compilacion.log'
    $errores = Join-Path $temporal 'errores.log'
    $proceso = Start-Process -FilePath $Compilador -ArgumentList 'AOUpdate.hhp' -WorkingDirectory $temporal `
        -Wait -PassThru -RedirectStandardOutput $log -RedirectStandardError $errores
    $texto = (Get-Content -LiteralPath $log, $errores -Raw -ErrorAction Stop) -join "`n"
    Write-Host $texto
    # HTML Help Workshop devuelve 1 al compilar correctamente, no 0.
    if ($proceso.ExitCode -ne 1 -or $texto -match '(?im)\bHHC\d+\s*:\s*(?:Error|Warning|Advertencia)\b') {
        throw "Compilación CHM no válida (código $($proceso.ExitCode)); se conserva el manual anterior."
    }
    if (!(Test-Path -LiteralPath $salida -PathType Leaf)) { throw 'No se generó AOUpdate.chm.' }
    $bytes = [System.IO.File]::ReadAllBytes($salida)
    if ($bytes.Length -lt 96 -or [System.Text.Encoding]::ASCII.GetString($bytes, 0, 4) -ne 'ITSF') {
        throw 'El CHM generado no tiene una cabecera válida.'
    }
    Copy-Item -LiteralPath $salida -Destination $destino -Force
    Write-Host "Manual compilado: $destino" -ForegroundColor Green
    Write-Host 'Valida visualmente índice, búsqueda, contenido y ayuda F1 antes de publicar.'
}
finally {
    if (Test-Path -LiteralPath $temporal) { Remove-Item -LiteralPath $temporal -Recurse -Force }
}
