using CmlLib.Core.Auth;
using Spectre.Console;

class Program
{
    public static async Task Main()
    {
        var minecraft = new Minecraft();

        AnsiConsole.MarkupLine(
            "[green]Bem-vindo ao [/][white]LomaLauncher![/]");

        string nome;

        do
        {
            nome = Menus.Perguntar(
                "Qual o nome do [green]perfil local[/]: ").Trim();

            if (string.IsNullOrWhiteSpace(nome))
            {
                AnsiConsole.MarkupLine(
                    "[red]O nome do perfil não pode ficar vazio.[/]");
            }
        }
        while (string.IsNullOrWhiteSpace(nome));

        var sessao = MSession.CreateOfflineSession(nome);

        AnsiConsole.MarkupLine(
            $"[yellow]Perfil local criado:[/] [green]{sessao.Username}[/]");

        AnsiConsole.MarkupLine(
            "[yellow]Este launcher não autentica contas Microsoft. " +
            "O perfil local só funciona em ambientes que aceitam sessões offline.[/]");

        var memoria = Menus.EscolherMemoria();

        AnsiConsole.MarkupLine(
            $"[white]RAM selecionada:[/] [green]{memoria / 1024} GB[/]");

        var versao = await minecraft.PerguntarVersao();

        var baixar = Menus.Confirmar(
            "Deseja baixar a versão se não tiver baixada?");

        await minecraft.AbrirMinecraft(
            sessao,
            versao,
            memoria,
            baixar);
    }
}
