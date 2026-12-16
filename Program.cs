using CmlLib.Core.Auth;
using Spectre.Console;

class Program
{
    public static async Task Main()
    {
        MSession sessao;

        var minecraft = new Minecraft();
        var minecraftAuth = new MinecraftAuth();
        var minecraftSkin = new MinecraftSkin();

        AnsiConsole.MarkupLine(
            "[green]Bem-vindo ao [/][white]LomaLauncher![/]");

        var fazerLogin =
            Menus.Confirmar("Deseja logar na Microsoft?");

        if (fazerLogin)
        {
            sessao = await minecraftAuth.FazerLogin();

            AnsiConsole.MarkupLine(
                $"[white]Você está logado como[/] [green]{sessao.Username}[/]");

            var escolherSkin =
                Menus.Confirmar("Deseja escolher uma skin?");

            if (escolherSkin)
            {
                var arquivo = minecraftSkin.EscolherArquivo();

                if (arquivo != null)
                {
                    AnsiConsole.MarkupLine(
                        $"[green]Skin selecionada:[/] {arquivo}");

                    var adicionarConta = Menus.Confirmar(
                        "Deseja adicionar esta skin à sua conta Microsoft?");

                    if (adicionarConta)
                    {
                        AnsiConsole.MarkupLine(
                            "[yellow]O upload da skin será configurado na próxima etapa.[/]");
                    }
                }
            }
        }
        else
        {
            var nome = Menus.Perguntar(
                "Qual o nome do [green]perfil[/]: ");

            sessao = MSession.CreateOfflineSession(nome);

            AnsiConsole.MarkupLine(
                "[yellow]Você está jogando no modo offline.[/]");
        }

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
