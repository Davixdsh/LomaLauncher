# LomaLauncher

A lightweight, terminal-based launcher for **Minecraft: Java Edition** on Windows, built with **C# and .NET 10**.

LomaLauncher creates a local offline profile, lets the user choose a Minecraft release and memory allocation, downloads game files when requested, and starts the game.

> **Authentication notice:** LomaLauncher does not support Microsoft account sign-in. It creates a local offline session only. This does not authenticate ownership of Minecraft or provide access to online services and servers that require an authenticated Microsoft/Minecraft account. Offline sessions work only in environments that explicitly allow them.

> **Independent project notice:** LomaLauncher is not an official Minecraft product and is not approved by or associated with Mojang or Microsoft. Minecraft is a trademark of its respective owner.

**Languages:** [English](#english) · [Português](#português)

---

## English

### Features

- Creates a local offline profile using a name entered by the user.
- Selection from the available Minecraft Java Edition release versions.
- Memory allocation presets from 2 GB to 12 GB.
- Option to download a selected version when it is not already installed.
- Option to build the launch process for a version that is already installed.
- Terminal-based interface powered by Spectre.Console.

### Not supported

- Microsoft account sign-in and Microsoft authentication.
- Online services or multiplayer servers that require an authenticated Minecraft account.
- Skin selection or skin upload. The previous skin-file selection flow was removed because it did not upload or apply the selected skin.

### Requirements

- Windows.
- .NET 10 SDK.
- Internet access when downloading game files.
- An environment that permits offline sessions. Offline profiles do not replace a valid Minecraft account or grant authenticated online access.

### Build and run

Clone the repository:

~~~bash
git clone https://github.com/Davixdsh/LomaLauncher.git
cd LomaLauncher
~~~

Restore dependencies:

~~~bash
dotnet restore LomaLauncher.sln
~~~

Build:

~~~bash
dotnet build LomaLauncher.sln --configuration Release
~~~

Run:

~~~bash
dotnet run --project LomaLauncher.csproj
~~~

### How to use

1. Start LomaLauncher.
2. Enter a name for the local profile.
3. Choose the amount of memory to allocate.
4. Select a Minecraft release version.
5. Choose whether the launcher should download the version if it is not installed.
6. LomaLauncher builds and starts the game process.

### Main dependencies

- [CmlLib.Core](https://www.nuget.org/packages/CmlLib.Core/)
- [Spectre.Console](https://www.nuget.org/packages/Spectre.Console/)

See the project file for the exact package versions.

---

## Português

### Sobre

O LomaLauncher é um launcher leve, executado pelo terminal, para **Minecraft: Java Edition** no Windows. Ele é desenvolvido em **C# com .NET 10**.

O LomaLauncher cria um perfil local offline, permite escolher uma versão release do Minecraft e a quantidade de memória RAM, baixa os arquivos do jogo quando solicitado e inicia o processo.

> **Aviso sobre autenticação:** o LomaLauncher não oferece login nem autenticação com conta Microsoft. Ele cria somente uma sessão local offline. Isso não autentica a propriedade do Minecraft nem permite acessar serviços online ou servidores que exijam uma conta Microsoft/Minecraft autenticada. Sessões offline só funcionam em ambientes que as aceitam explicitamente.

> **Aviso sobre a marca:** o LomaLauncher não é um produto oficial do Minecraft e não é aprovado nem associado à Mojang ou à Microsoft. Minecraft é uma marca registrada de seu respectivo proprietário.

### Funcionalidades

- Criação de perfil local offline com um nome escolhido pelo usuário.
- Seleção entre as versões release disponíveis do Minecraft Java Edition.
- Opções de memória RAM de 2 GB a 12 GB.
- Opção de baixar uma versão quando ela ainda não estiver instalada.
- Opção de iniciar uma versão que já esteja instalada.
- Interface de terminal utilizando Spectre.Console.

### O que não é oferecido

- Login ou autenticação de conta Microsoft.
- Serviços online ou servidores multiplayer que exijam uma conta Minecraft autenticada.
- Seleção ou envio de skins. A etapa antiga de seleção de arquivo foi removida porque não enviava nem aplicava a skin escolhida.

### Requisitos

- Windows.
- SDK do .NET 10.
- Acesso à internet para baixar os arquivos do jogo.
- Um ambiente que permita sessões offline. Perfis offline não substituem uma conta Minecraft válida nem concedem acesso online autenticado.

### Compilar e executar

Clone o repositório:

~~~bash
git clone https://github.com/Davixdsh/LomaLauncher.git
cd LomaLauncher
~~~

Restaure as dependências:

~~~bash
dotnet restore LomaLauncher.sln
~~~

Compile:

~~~bash
dotnet build LomaLauncher.sln --configuration Release
~~~

Execute:

~~~bash
dotnet run --project LomaLauncher.csproj
~~~

### Como utilizar

1. Inicie o LomaLauncher.
2. Informe um nome para o perfil local.
3. Escolha a quantidade de memória RAM.
4. Selecione uma versão release do Minecraft.
5. Escolha se deseja baixar a versão caso ela ainda não esteja instalada.
6. O launcher prepara e inicia o processo do jogo.

### Dependências principais

- [CmlLib.Core](https://www.nuget.org/packages/CmlLib.Core/)
- [Spectre.Console](https://www.nuget.org/packages/Spectre.Console/)

Consulte o arquivo do projeto para conferir as versões exatas dos pacotes.

---

## License / Licença

LomaLauncher is distributed under the **GNU General Public License v3.0 only (GPL-3.0-only)**. The complete license text is available in the [LICENSE](LICENSE) file.

O LomaLauncher é distribuído sob a **GNU General Public License versão 3.0 (GPL-3.0-only)**. O texto integral está no arquivo [LICENSE](LICENSE).

Project copyright information is provided in [COPYRIGHT](COPYRIGHT).

## Contributing / Contribuindo

Contributions, bug reports, and suggestions are welcome. Please describe changes clearly and do not submit proprietary Minecraft assets, credentials, or authentication tokens.

Contribuições, relatos de erros e sugestões são bem-vindos. Descreva as alterações claramente e não envie arquivos proprietários do Minecraft, credenciais ou tokens de autenticação.

## Disclaimer / Aviso

This is an independent community project. It is not affiliated with, endorsed by, or sponsored by Mojang or Microsoft.

Este é um projeto independente da comunidade. Não é afiliado, aprovado ou patrocinado pela Mojang ou pela Microsoft.
