using System.Diagnostics;
using CmlLib.Core;
using CmlLib.Core.Auth;
using CmlLib.Core.ProcessBuilder;
using Spectre.Console;

internal class Minecraft
{
    private readonly MinecraftLauncher launcher = new();

    public async Task AbrirMinecraft(
        MSession session,
        string versao,
        int memoriaRamMb,
        bool baixar = true)
    {
        Process jogo;

        MLaunchOption opcoes = new()
        {
            Session = session,
            MaximumRamMb = memoriaRamMb
        };

        if (baixar)
        {
            AnsiConsole.MarkupLine(
                $"[yellow]{Localization.DownloadingMinecraft} [/][white]{Markup.Escape(versao)}[/]");

            jogo = await launcher.InstallAndBuildProcessAsync(
                versao,
                opcoes);
        }
        else
        {
            AnsiConsole.MarkupLine(
                $"[yellow]{Localization.PreparingMinecraft} [/][white]{Markup.Escape(versao)}[/]");

            jogo = await launcher.BuildProcessAsync(
                versao,
                opcoes);
        }

        AnsiConsole.Status()
            .Start(
                Localization.StartingMinecraft(versao),
                ctx =>
                {
                    Thread.Sleep(2000);
                    jogo.Start();
                });
    }

    public async Task<string> PerguntarVersao()
    {
        var versoes = await launcher.GetAllVersionsAsync();

        var selecao = new SelectionPrompt<string>()
            .Title(Localization.SelectVersionTitle);

        foreach (var versao in versoes)
        {
            if (versao.Type == "release")
                selecao.AddChoice(versao.Name);
        }

        return AnsiConsole.Prompt(selecao);
    }
}
