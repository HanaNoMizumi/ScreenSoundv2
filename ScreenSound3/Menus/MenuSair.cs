using ScreenSound.Modelos;
namespace ScreenSound.Menus;

    internal class MenuSair : Menu
    {
        internal override void Executar(Dictionary<string, Artista> artistasRegistrados)
        {
        Console.WriteLine("Até mais!");
        }
    }
