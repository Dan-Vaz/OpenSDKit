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

## ⚡ Execute agora pelo PowerShell

**Abra o PowerShell, cole este comando e aperte Enter:**

</div>

```powershell
irm https://tinyurl.com/opensdkit | iex
```

<div align="center">

Funciona em **qualquer computador com Windows 10 ou 11** e internet.<br>
Não precisa baixar nem instalar nada, e abre sempre a versão mais recente.

<img src="docs/img/inicio.png" width="850" alt="Tela inicial do OpenSDKit">

</div>

## Por que o OpenSDKit existe

Quem trabalha com suporte repete as mesmas tarefas todos os dias: preparar um computador, instalar os programas de sempre, destravar a fila de impressão, limpar o disco, descobrir por que a rede caiu. Cada uma fica em um lugar diferente do Windows.

O OpenSDKit nasceu dessa rotina. O nome vem de *Open Service Desk Kit*: um kit aberto para o Service Desk. Ele reúne essas tarefas em uma ferramenta simples, pensada para o ritmo do atendimento: abrir, resolver e seguir para o próximo chamado.

## Três jeitos de abrir

### 1. Comando no PowerShell (recomendado)

Clique no menu **Iniciar**, digite **PowerShell**, abra e cole:

```powershell
irm https://tinyurl.com/opensdkit | iex
```

Serve para qualquer computador, sem baixar nada antes.

### 2. Atalho com ícone

Baixe o **[OpenSDKit.exe](https://github.com/Dan-Vaz/OpenSDKit/raw/main/OpenSDKit.exe)** e dê dois cliques. Bom para deixar na área de trabalho ou no pendrive.

### 3. Atalho em texto simples

Baixe o **[OpenSDKit.bat](OpenSDKit.bat)** e dê dois cliques. Para quem prefere ler o conteúdo antes de abrir.

### Bom saber

Os três abrem a mesma ferramenta, sempre na versão mais recente, e precisam de internet.

- **Permissão de administrador:** o Windows vai pedir. Você pode recusar: a ferramenta abre do mesmo jeito, só com as ações administrativas bloqueadas.
- **Aviso no .exe:** ele não tem assinatura digital, então o Windows ou o antivírus pode alertar. O código dele está em [atalho/OpenSDKit.cs](atalho/OpenSDKit.cs). Se a sua empresa bloquear, use o comando.
- **Rede que bloqueia links curtos:** use o endereço completo no comando: `irm https://raw.githubusercontent.com/Dan-Vaz/OpenSDKit/main/OpenSDKit.ps1 | iex`

## O que ele faz

| | |
|---|---|
| **Checklist** | Roteiro de preparação e entrega do computador, que cada empresa pode editar do seu jeito |
| **Instalar aplicativos** | Lista editável com os programas mais comuns, instalados pelo winget e pelo Chocolatey na versão mais nova disponível. Se o programa já existe, ele é atualizado |
| **Pacote Extra** | Espaço para cadastrar os instaladores da sua empresa e instalar vários de uma vez |
| **Drivers** | Busca de drivers com o Snappy Driver Installer Origin |
| **Rede** | DNS, IP, Winsock, ping, Wi-Fi, conexões e unidades mapeadas |
| **Diagnóstico** | Relatório do sistema, hardware, drivers e os erros recentes registrados pelo Windows |
| **Limpeza e otimização** | Arquivos temporários, cache, SFC, DISM, CHKDSK e análise de disco |
| **Ferramentas** | Desinstalador que procura resíduos e só apaga o que você marcar, e reinício da fila de impressão |
| **Logs** | Histórico do que foi feito na máquina |

<div align="center">
<img src="docs/img/checklist.png" width="420" alt="Checklist de preparação">
<img src="docs/img/instalar.png" width="420" alt="Instalação de aplicativos no tema claro">
</div>

## Do jeito da sua empresa

- **Checklist:** clique em **Editar Checklist** e escreva as etapas da sua empresa, uma por linha. Com **Exportar** e **Importar**, toda a equipe usa o mesmo roteiro.
- **Lista de programas:** na aba **Instalar Aplicativos**, busque um programa e clique em **Adicionar a Lista Padrao**. Para tirar, marque e clique em **Remover**. Também dá para exportar e importar a lista.
- **Pacote Extra:** na aba **Instalar Aplicativos**, use **Adicionar** para cadastrar seus próprios instaladores `.exe` ou `.msi`.

O que você personaliza fica só naquele computador, em `C:\ProgramData\OpenSDKit`, e nunca é enviado para o GitHub. As atualizações da ferramenta mantêm o seu checklist e a sua lista. Para usar os mesmos em outra máquina, exporte e importe.

## Antes de usar

- O código está todo em um arquivo, [OpenSDKit.ps1](OpenSDKit.ps1). Leia antes de executar, principalmente em ambiente corporativo.
- Algumas ações apagam arquivos ou alteram o Windows. Teste em uma máquina de laboratório antes de usar em produção.
- O winget e o Chocolatey só são instalados se você aceitar. Ao abrir, a ferramenta apenas verifica se eles existem.
- Os programas instalados pertencem aos seus fabricantes. Confira se a licença de cada um permite o uso na sua empresa.

## Em desenvolvimento

O OpenSDKit está na versão 0.3 e vai mudar bastante. Encontrou um problema ou tem uma ideia que ajudaria no seu dia a dia? [Abra uma issue](https://github.com/Dan-Vaz/OpenSDKit/issues). Sugestões de quem está no atendimento são as mais valiosas.

## Quem fez

Criado por **Daniel Vaz**, analista de Service Desk, para ajudar quem vive a mesma rotina.

[danvaz.com.br](https://danvaz.com.br) · [GitHub](https://github.com/Dan-Vaz)

Distribuído sob a [licença MIT](LICENSE): use, adapte e compartilhe, mantendo o crédito ao autor.
