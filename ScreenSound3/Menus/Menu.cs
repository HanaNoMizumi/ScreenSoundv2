using ScreenSound.Modelos;
namespace ScreenSound.Menus;

internal class Menu
{
    public void ExibirTituloDaOpcao(string titulo)
    {
        int quantidadeDeLetras = titulo.Length / 6 - 2;
        string asteriscos = string.Empty.PadLeft(quantidadeDeLetras, '*');
        Console.WriteLine(titulo);
        Console.WriteLine(asteriscos + "\n");
    }

    internal virtual void Executar(Dictionary<string, Artista> artistasRegistrados)
    {
        Console.Clear();
    }

}
