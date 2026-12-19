@echo off
title OpenSDKit
:: OpenSDKit - criado por Daniel Vaz - https://github.com/Dan-Vaz/OpenSDKit
:: Baixa e abre sempre a versao mais recente.
set OPENSDKIT_URL=https://raw.githubusercontent.com/Dan-Vaz/OpenSDKit/main/OpenSDKit.ps1

echo.
echo  OpenSDKit - a caixa de ferramentas do Service Desk
echo  Abrindo, aguarde...
echo.

powershell.exe -NoProfile -STA -Command "[Net.ServicePointManager]::SecurityProtocol=[Net.SecurityProtocolType]::Tls12; try { $src=Invoke-RestMethod -Uri $env:OPENSDKIT_URL -TimeoutSec 30 } catch { exit 1 }; Invoke-Expression $src"

if errorlevel 1 (
    echo.
    echo  Nao foi possivel abrir o OpenSDKit.
    echo  Verifique a conexao com a internet e tente novamente.
    echo.
    pause
)
