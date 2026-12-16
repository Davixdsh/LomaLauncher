using System.Globalization;

internal static class Localization
{
    // Uses the Windows/user preferred UI language through .NET.
    // Portuguese is selected for any Portuguese locale; English is the fallback.
    private static readonly bool IsPortuguese =
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals(
            "pt",
            StringComparison.OrdinalIgnoreCase);

    public static string Welcome =>
        IsPortuguese
            ? "[green]Bem-vindo ao [/][white]LomaLauncher![/]"
            : "[green]Welcome to [/][white]LomaLauncher![/]";

    public static string LocalProfileNamePrompt =>
        IsPortuguese
            ? "Nome do [green]perfil local[/]: "
            : "Enter the [green]local profile name[/]: ";

    public static string EmptyProfileName =>
        IsPortuguese
            ? "[red]O nome do perfil não pode ficar vazio.[/]"
            : "[red]The profile name cannot be empty.[/]";

    public static string LocalProfileCreated =>
        IsPortuguese ? "Perfil local criado:" : "Local profile created:";

    public static string OfflineSessionNotice =>
        IsPortuguese
            ? "[yellow]O LomaLauncher não autentica contas Microsoft. O perfil local só funciona em ambientes que aceitam sessões offline.[/]"
            : "[yellow]LomaLauncher does not authenticate Microsoft accounts. Local profiles only work in environments that allow offline sessions.[/]";

    public static string MemorySelected =>
        IsPortuguese ? "[white]RAM selecionada:[/]" : "[white]Selected memory:[/]";

    public static string SelectVersionTitle =>
        IsPortuguese
            ? "[white bold]Selecione a versão[/]"
            : "[white bold]Select a version[/]";

    public static string MemoryQuestion =>
        IsPortuguese
            ? "[white bold]Quanta RAM deseja alocar?[/]"
            : "[white bold]How much RAM do you want to allocate?[/]";

    public static string DownloadVersionQuestion =>
        IsPortuguese
            ? "Deseja baixar a versão se ela ainda não estiver instalada?"
            : "Would you like to download the version if it is not already installed?";

    public static string DownloadingMinecraft =>
        IsPortuguese ? "Baixando Minecraft" : "Downloading Minecraft";

    public static string PreparingMinecraft =>
        IsPortuguese ? "Preparando o processo de" : "Preparing launch process for";

    public static string StartingMinecraft(string version) =>
        IsPortuguese
            ? $"Iniciando Minecraft {version}"
            : $"Starting Minecraft {version}";
}
