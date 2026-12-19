# Gera o OpenSDKit.exe com o compilador que ja vem no Windows.
$ErrorActionPreference = "Stop"
$raiz = Split-Path $PSScriptRoot -Parent
$csc  = Join-Path $env:SystemRoot "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $csc /nologo /target:winexe /optimize+ /platform:anycpu "/win32icon:$PSScriptRoot\OpenSDKit.ico" /reference:System.Windows.Forms.dll "/out:$raiz\OpenSDKit.exe" "$PSScriptRoot\OpenSDKit.cs"
if ($LASTEXITCODE -ne 0) { throw "A compilacao falhou." }
Get-Item "$raiz\OpenSDKit.exe" | Select-Object Name, Length
