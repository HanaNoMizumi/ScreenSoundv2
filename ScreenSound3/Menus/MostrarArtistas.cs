using ScreenSound.Modelos;
namespace ScreenSound.Menus;

internal class MostrarArtistas : Menu
{
    internal override void Executar(Dictionary<string, Artista> artistasRegistrados)
    {
        base.Executar(artistasRegistrados);
        ExibirTituloDaOpcao(@"
░█████╗░██████╗░████████╗██╗░██████╗████████╗░█████╗░░██████╗
██╔══██╗██╔══██╗╚══██╔══╝██║██╔════╝╚══██╔══╝██╔══██╗██╔════╝
███████║██████╔╝░░░██║░░░██║╚█████╗░░░░██║░░░███████║╚█████╗░
██╔══██║██╔══██╗░░░██║░░░██║░╚═══██╗░░░██║░░░██╔══██║░╚═══██╗
██║░░██║██║░░██║░░░██║░░░██║██████╔╝░░░██║░░░██║░░██║██████╔╝
╚═╝░░╚═╝╚═╝░░╚═╝░░░╚═╝░░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝╚═════╝░");

        foreach (string artista in artistasRegistrados.Keys)
        {
            Console.WriteLine($"Artista: {artista}");
        }

        Console.WriteLine("\nDigite uma tecla para voltar ao menu principal");
        Console.ReadKey();
        Console.Clear();

    }
}
