@echo off
title DeskKit
:: DeskKit - criado por Daniel Vaz - https://github.com/Dan-Vaz/deskkit
:: Baixa e abre sempre a versao mais recente.
set DESKKIT_URL=https://raw.githubusercontent.com/Dan-Vaz/deskkit/main/DeskKit.ps1

echo.
echo  DeskKit - a caixa de ferramentas do Service Desk
echo  Abrindo, aguarde...
echo.

powershell.exe -NoProfile -STA -Command "[Net.ServicePointManager]::SecurityProtocol=[Net.SecurityProtocolType]::Tls12; try { $src=Invoke-RestMethod -Uri $env:DESKKIT_URL -TimeoutSec 30 } catch { exit 1 }; Invoke-Expression $src"

if errorlevel 1 (
    echo.
    echo  Nao foi possivel abrir o DeskKit.
    echo  Verifique a conexao com a internet e tente novamente.
    echo.
    pause
)
