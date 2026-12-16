# LomaLauncher

**Current version: 0.1.0** · Windows 10/11 · x64 · Single-file executable

A lightweight, terminal-based launcher for **Minecraft: Java Edition** on Windows, built with **C# and .NET 10**.

LomaLauncher creates a local offline profile, lets the user choose a Minecraft release and memory allocation, downloads game files when requested, and starts the game.

**Download:** [LomaLauncher.exe — v0.1.0](https://github.com/Davixdsh/LomaLauncher/releases/download/v0.1.0/LomaLauncher.exe)

The release is distributed as one self-contained executable. Download the EXE and run it directly; there is no ZIP to extract and no separate .NET Runtime installation required.

**Automatic interface language:** LomaLauncher detects the Windows preferred display language at startup. Portuguese Windows settings select Portuguese; other languages currently use English as the fallback.

> **Authentication notice:** LomaLauncher does not support Microsoft account sign-in. It creates a local offline session only. This does not authenticate ownership of Minecraft or provide access to online services and servers that require an authenticated Microsoft/Minecraft account. Offline sessions work only in environments that explicitly allow them.

> **Independent project notice:** LomaLauncher is not an official Minecraft product and is not approved by or associated with Mojang or Microsoft. Minecraft is a trademark of its respective owner.

---

## Features

- Single-file, self-contained Windows x64 executable.
- Automatically selects Portuguese or English based on the Windows preferred UI language.
- Creates a local offline profile using a name entered by the user.
- Lets users select available Minecraft Java Edition release versions.
- Memory allocation presets from 2 GB to 12 GB.
- Can download a selected version when it is not already installed.
- Can build the launch process for a version that is already installed.
- Terminal-based interface powered by Spectre.Console.

## Latest release

| Item | Value |
|---|---|
| Version | **0.1.0** |
| Platform | Windows 10/11 x64 |
| Download | [LomaLauncher.exe](https://github.com/Davixdsh/LomaLauncher/releases/download/v0.1.0/LomaLauncher.exe) |
| Package | One self-contained EXE |
| .NET Runtime | Included |

See the [GitHub Releases page](https://github.com/Davixdsh/LomaLauncher/releases) for published versions.

## Language selection

The launcher reads the .NET `CultureInfo.CurrentUICulture`, which normally reflects the Windows/user preferred UI language:

- Portuguese locales (`pt`, including `pt-BR` and `pt-PT`) use Portuguese.
- Other locales currently use English as the fallback.

Additional translations can be added later without changing the launcher workflow.

## Not supported

- Microsoft account sign-in and Microsoft authentication.
- Online services or multiplayer servers that require an authenticated Minecraft account.
- Skin selection or skin upload.

## Requirements

To run the published executable:

- Windows 10 or Windows 11, 64-bit.
- Internet access when downloading game files.
- An environment that permits offline sessions. Offline profiles do not replace a valid Minecraft account or grant authenticated online access.

To build from source:

- .NET 10 SDK.

## Build from source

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

## How to use

1. Download `LomaLauncher.exe` from the [latest release](https://github.com/Davixdsh/LomaLauncher/releases/latest).
2. Run the executable on Windows 10/11 x64.
3. Enter a name for the local profile.
4. Choose the amount of memory to allocate.
5. Select a Minecraft release version.
6. Choose whether the launcher should download the version if it is not installed.
7. LomaLauncher builds and starts the game process.

## Main dependencies

- [CmlLib.Core](https://www.nuget.org/packages/CmlLib.Core/)
- [Spectre.Console](https://www.nuget.org/packages/Spectre.Console/)

See the project file for the exact package versions.

## License

LomaLauncher is distributed under the **GNU General Public License v3.0 only (GPL-3.0-only)**. The complete license text is available in the [LICENSE](LICENSE) file.

Project copyright information is provided in [COPYRIGHT](COPYRIGHT).

## Contributing

Contributions, bug reports, and suggestions are welcome. Please describe changes clearly and do not submit proprietary Minecraft assets, credentials, or authentication tokens.

## Disclaimer

This is an independent community project. It is not affiliated with, endorsed by, or sponsored by Mojang or Microsoft.
