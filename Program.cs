using CmlLib.Core.Auth;
using Spectre.Console;

class Program
{
    public static async Task Main()
    {
        var minecraft = new Minecraft();

        AnsiConsole.MarkupLine(Localization.Welcome);

        string nome;

        do
        {
            nome = Menus.Perguntar(Localization.LocalProfileNamePrompt).Trim();

            if (string.IsNullOrWhiteSpace(nome))
            {
                AnsiConsole.MarkupLine(Localization.EmptyProfileName);
            }
        }
        while (string.IsNullOrWhiteSpace(nome));

        var sessao = MSession.CreateOfflineSession(nome);

        AnsiConsole.MarkupLine(
            $"[yellow]{Localization.LocalProfileCreated}[/] [green]{Markup.Escape(sessao.Username ?? nome)}[/]");

        AnsiConsole.MarkupLine(Localization.OfflineSessionNotice);

        var memoria = Menus.EscolherMemoria();

        AnsiConsole.MarkupLine(
            $"{Localization.MemorySelected} [green]{memoria / 1024} GB[/]");

        var versao = await minecraft.PerguntarVersao();

        var baixar = Menus.Confirmar(Localization.DownloadVersionQuestion);

        await minecraft.AbrirMinecraft(
            sessao,
            versao,
            memoria,
            baixar);
    }
}
