# LomaLauncher

A lightweight, terminal-based launcher for **Minecraft: Java Edition** on Windows, built with **C# and .NET 10**.

LomaLauncher provides a simple command-line workflow for signing in, choosing a Minecraft release, selecting memory allocation, downloading game files when needed, and starting the game.

> **Independent project notice:** LomaLauncher is not an official Minecraft product and is not approved by or associated with Mojang or Microsoft. Minecraft is a trademark of its respective owner.

**Languages:** [English](#english) · [Português](#português)

---

## English

### Features

- Microsoft account sign-in through the CmlLib authentication library.
- Offline profile option for environments that allow offline sessions.
- Selection from the available Minecraft Java Edition release versions.
- Memory allocation presets from 2 GB to 12 GB.
- Option to download a selected version when it is not already installed.
- Option to build the launch process for a version that is already installed.
- Local PNG skin-file selection.

### Current limitations

- Selecting a skin file is implemented, but uploading that skin to a Microsoft account is **not implemented yet**.
- The launcher currently targets Windows; it is not a Minecraft Bedrock launcher.
- Offline profiles are not Microsoft authentication and are not a way to bypass Minecraft ownership or server authentication. They only work in environments that explicitly allow offline sessions.

### Requirements

- Windows.
- .NET 10 SDK.
- Internet access for Microsoft sign-in and downloading game files.
- A valid Minecraft: Java Edition entitlement for normal authenticated gameplay.

### Build and run

Clone the repository:

\`\`\`bash
git clone https://github.com/Davixdsh/LomaLauncher.git
cd LomaLauncher
\`\`\`

Restore dependencies:

\`\`\`bash
dotnet restore LomaLauncher.sln
\`\`\`

Build:

\`\`\`bash
dotnet build LomaLauncher.sln --configuration Release
\`\`\`

Run:

\`\`\`bash
dotnet run --project LomaLauncher.csproj
\`\`\`

### How to use

1. Start LomaLauncher.
2. Choose whether to sign in with a Microsoft account or use an offline profile where permitted.
3. If signed in, you can select a local PNG skin file. Skin upload is not available yet.
4. Choose the amount of memory to allocate.
5. Select a Minecraft release version.
6. Choose whether the launcher should download the version if it is not installed.
7. LomaLauncher builds and starts the game process.

### Main dependencies

- [CmlLib.Core](https://www.nuget.org/packages/CmlLib.Core/)
- [CmlLib.Core.Auth.Microsoft](https://www.nuget.org/packages/CmlLib.Core.Auth.Microsoft/)
- [Spectre.Console](https://www.nuget.org/packages/Spectre.Console/)

See the project file for the exact package versions.

---

## Português

### Sobre

O LomaLauncher é um launcher leve, executado pelo terminal, para **Minecraft: Java Edition** no Windows. Ele é desenvolvido em **C# com .NET 10**.

O objetivo é oferecer um fluxo simples para autenticar uma conta Microsoft, escolher uma versão do Minecraft, definir a memória RAM, baixar os arquivos necessários e iniciar o jogo.

### Funcionalidades

- Login com conta Microsoft por meio da biblioteca de autenticação CmlLib.
- Opção de perfil offline em ambientes que permitem sessões offline.
- Seleção entre as versões release disponíveis do Minecraft Java Edition.
- Opções de memória RAM de 2 GB a 12 GB.
- Opção de baixar uma versão quando ela ainda não estiver instalada.
- Opção de iniciar uma versão que já esteja instalada.
- Seleção de um arquivo de skin local no formato PNG.

### Limitações atuais

- A seleção do arquivo de skin está implementada, mas o envio da skin para a conta Microsoft **ainda não foi implementado**.
- Atualmente, o launcher é voltado ao Windows e não é um launcher de Minecraft Bedrock.
- O perfil offline não equivale à autenticação Microsoft e não serve para contornar a licença do Minecraft ou a autenticação de servidores. Ele só funciona em ambientes que permitem explicitamente sessões offline.

### Requisitos

- Windows.
- SDK do .NET 10.
- Acesso à internet para login Microsoft e download dos arquivos do jogo.
- Uma licença válida de Minecraft: Java Edition para jogar normalmente com autenticação.

### Compilar e executar

Clone o repositório:

\`\`\`bash
git clone https://github.com/Davixdsh/LomaLauncher.git
cd LomaLauncher
\`\`\`

Restaure as dependências:

\`\`\`bash
dotnet restore LomaLauncher.sln
\`\`\`

Compile:

\`\`\`bash
dotnet build LomaLauncher.sln --configuration Release
\`\`\`

Execute:

\`\`\`bash
dotnet run --project LomaLauncher.csproj
\`\`\`

### Como utilizar

1. Inicie o LomaLauncher.
2. Escolha entre entrar com uma conta Microsoft ou utilizar um perfil offline em um ambiente que permita esse tipo de sessão.
3. Após o login, você poderá selecionar um arquivo PNG de skin. O envio para a conta ainda não está disponível.
4. Escolha a quantidade de memória RAM.
5. Selecione uma versão release do Minecraft.
6. Escolha se deseja baixar a versão caso ela ainda não esteja instalada.
7. O launcher prepara e inicia o processo do jogo.

---

## License / Licença

LomaLauncher is distributed under the **GNU General Public License v3.0 only (GPL-3.0-only)**. The complete license text is available in the [LICENSE](LICENSE) file.

O LomaLauncher é distribuído sob a **GNU General Public License versão 3.0 (GPL-3.0-only)**. O texto integral está no arquivo [LICENSE](LICENSE).

Project copyright information is provided in [COPYRIGHT](COPYRIGHT).

## Contributing / Contribuindo

Contributions, bug reports, and suggestions are welcome. Before opening a pull request, describe the change clearly and make sure it does not introduce proprietary Minecraft assets or credentials.

Contribuições, relatos de erros e sugestões são bem-vindos. Antes de abrir um pull request, descreva a alteração e verifique se ela não inclui arquivos proprietários do Minecraft ou credenciais.

## Disclaimer / Aviso

This is an independent community project. It is not affiliated with, endorsed by, or sponsored by Mojang or Microsoft.

Este é um projeto independente da comunidade. Não é afiliado, aprovado ou patrocinado pela Mojang ou pela Microsoft.
