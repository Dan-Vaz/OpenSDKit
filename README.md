<div align="center">

<img src="docs/img/opensdkit.png" width="96" alt="Logo do OpenSDKit">

# OpenSDKit

**A caixa de ferramentas de quem trabalha com Service Desk.**

Prepare, diagnostique e cuide de computadores Windows em uma única janela.<br>
Gratuito, de código aberto e sem instalar nada na máquina.

![Windows 10 e 11](https://img.shields.io/badge/Windows-10%20e%2011-2563EB)
![PowerShell 5.1](https://img.shields.io/badge/PowerShell-5.1-06B6D4)
[![Licença MIT](https://img.shields.io/badge/licen%C3%A7a-MIT-22C55E)](LICENSE)
![Em desenvolvimento](https://img.shields.io/badge/status-em%20desenvolvimento-F59E0B)

<img src="docs/img/inicio.png" width="850" alt="Tela inicial do OpenSDKit">

</div>

## Por que o OpenSDKit existe

Quem trabalha com suporte repete as mesmas tarefas todos os dias: preparar um computador, instalar os programas de sempre, destravar a fila de impressão, limpar o disco, descobrir por que a rede caiu. Cada uma fica em um lugar diferente do Windows.

O OpenSDKit nasceu dessa rotina. O nome vem de *Open Service Desk Kit*: um kit aberto para o Service Desk. Ele reúne essas tarefas em uma ferramenta simples, pensada para o ritmo do atendimento: abrir, resolver e seguir para o próximo chamado.

## Comece em um minuto

Abra o PowerShell e cole:

```powershell
irm https://tinyurl.com/opensdkit | iex
```

O link curto aponta para o arquivo [OpenSDKit.ps1](https://raw.githubusercontent.com/Dan-Vaz/OpenSDKit/main/OpenSDKit.ps1) deste repositório. Se a sua rede bloquear encurtadores, use o endereço completo no lugar dele.

Se preferir dar dois cliques, baixe o [OpenSDKit.bat](OpenSDKit.bat). Nos dois casos, você abre sempre a versão mais recente.

O Windows vai pedir permissão de administrador. Você pode recusar: a ferramenta abre do mesmo jeito, só com as ações administrativas bloqueadas.

## O que ele faz

| | |
|---|---|
| **Checklist** | Roteiro de preparação e entrega do computador, com o progresso salvo na máquina |
| **Instalar aplicativos** | Lista padrão com os programas mais comuns, além de busca no winget e no Chocolatey |
| **Pacote Extra** | Espaço para cadastrar os instaladores da sua empresa e instalar vários de uma vez |
| **Drivers** | Busca de drivers com o Snappy Driver Installer Origin |
| **Rede** | DNS, IP, Winsock, ping, Wi-Fi, conexões e unidades mapeadas |
| **Impressão** | Reinício do spooler e monitor de impressoras com nível de toner via SNMP |
| **Diagnóstico** | Relatório do sistema, hardware, drivers e eventos |
| **Limpeza e otimização** | Arquivos temporários, cache, SFC, DISM, CHKDSK e análise de disco |
| **Ferramentas** | Desinstalador que procura resíduos e deixa você revisar antes de apagar |
| **Logs** | Histórico do que foi feito na máquina |

<div align="center">
<img src="docs/img/checklist.png" width="420" alt="Checklist de preparação">
<img src="docs/img/instalar.png" width="420" alt="Instalação de aplicativos no tema claro">
</div>

## Do jeito da sua empresa

Na aba **Instalar Aplicativos**, use **Adicionar** no Pacote Extra para cadastrar seus próprios instaladores `.exe` ou `.msi`. Em **Impressão**, informe o servidor de impressão da sua rede. Sem configurar nada, o OpenSDKit usa as impressoras do próprio computador.

As configurações ficam só na máquina, em `C:\ProgramData\OpenSDKit`.

## Antes de usar

- O código está todo em um arquivo, [OpenSDKit.ps1](OpenSDKit.ps1). Leia antes de executar, principalmente em ambiente corporativo.
- Algumas ações apagam arquivos ou alteram o Windows. Teste em uma máquina de laboratório antes de usar em produção.
- Os programas instalados pertencem aos seus fabricantes. Confira se a licença de cada um permite o uso na sua empresa.

## Em desenvolvimento

O OpenSDKit está na versão 0.1 e vai mudar bastante. Encontrou um problema ou tem uma ideia que ajudaria no seu dia a dia? [Abra uma issue](https://github.com/Dan-Vaz/OpenSDKit/issues). Sugestões de quem está no atendimento são as mais valiosas.

## Quem fez

Criado por **Daniel Vaz**, analista de Service Desk, para ajudar quem vive a mesma rotina.

[danvaz.com.br](https://danvaz.com.br) · [GitHub](https://github.com/Dan-Vaz)

Distribuído sob a [licença MIT](LICENSE): use, adapte e compartilhe, mantendo o crédito ao autor.
