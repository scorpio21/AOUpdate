param([Parameter(Mandatory=$true)][ValidateSet('Antes','Despues')][string]$Modo)
$ErrorActionPreference = 'Stop'
$raiz = Split-Path -Parent $PSScriptRoot
$registro = Join-Path ([System.IO.Path]::GetTempPath()) ('AOUpdate-Disenador-' + [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes($raiz)).Replace('/','_').Replace('+','-') + '.json')
$actual = @(Get-ChildItem (Join-Path $raiz 'Forms') -File -Recurse | Where-Object { $_.Name -match '^Frm.*\.(cs|Designer\.cs|resx)$' } | Sort-Object FullName | ForEach-Object { [pscustomobject]@{ Nombre = $_.FullName.Substring($raiz.Length + 1); SHA256 = (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash } })
if ($Modo -eq 'Antes') {
    ConvertTo-Json -InputObject $actual | Set-Content -LiteralPath $registro -Encoding UTF8
    Write-Host "Referencia guardada: $($actual.Count) archivos."
} else {
    if (-not (Test-Path -LiteralPath $registro)) { throw 'Ejecute primero con -Modo Antes.' }
    $anterior = @(Get-Content -LiteralPath $registro -Raw | ConvertFrom-Json | ForEach-Object { $_ })
    $a = @{}; $b = @{}
    foreach ($item in $anterior) { $a[$item.Nombre] = $item.SHA256 }
    foreach ($item in $actual) { $b[$item.Nombre] = $item.SHA256 }
    $cambios = @(foreach ($nombre in @(@($a.Keys) + @($b.Keys) | Sort-Object -Unique)) {
        if ($a[$nombre] -ne $b[$nombre]) { [pscustomobject]@{ Nombre = $nombre; Antes = $a[$nombre]; Despues = $b[$nombre] } }
    })
    if ($cambios.Count -eq 0) { Write-Host 'SIN CAMBIOS DE CONTENIDO (SHA-256).' }
    else { $cambios | Format-Table -AutoSize }
}
