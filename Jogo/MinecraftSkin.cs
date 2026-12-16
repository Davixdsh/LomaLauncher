using System.Windows.Forms;

class MinecraftSkin
{
    public string? EscolherArquivo()
    {
        using var dialog = new OpenFileDialog();

        dialog.Title = "Selecione sua skin";
        dialog.Filter = "Skin Minecraft (*.png)|*.png";
        dialog.Multiselect = false;

        if (dialog.ShowDialog() == DialogResult.OK)
            return dialog.FileName;

        return null;
    }
}
