using System.Collections.ObjectModel;
using Spectre.Console;

class Menus
{
    public static string Perguntar(string texto)
    {
        return AnsiConsole.Ask<string>(texto);
    }

    public static bool Confirmar(string texto)
    {
        return AnsiConsole.Confirm(texto);
    }

    public static async Task<string> Escolher(
        ReadOnlyCollection<string> versoes,
        string titulo)
    {
        var selecao = new SelectionPrompt<string>()
            .Title(titulo);

        foreach (var versao in versoes)
            selecao.AddChoice(versao);

        return AnsiConsole.Prompt(selecao);
    }

    public static int EscolherMemoria()
    {
        var opcoes = new SelectionPrompt<string>()
            .Title("[white bold]Quanto de RAM deseja usar?[/]");

        opcoes.AddChoice("2 GB");
        opcoes.AddChoice("4 GB");
        opcoes.AddChoice("6 GB");
        opcoes.AddChoice("8 GB");
        opcoes.AddChoice("10 GB");
        opcoes.AddChoice("12 GB");

        var escolha = AnsiConsole.Prompt(opcoes);

        return escolha switch
        {
            "2 GB" => 2048,
            "4 GB" => 4096,
            "6 GB" => 6144,
            "8 GB" => 8192,
            "10 GB" => 10240,
            "12 GB" => 12288,
            _ => 4096
        };
    }
}
