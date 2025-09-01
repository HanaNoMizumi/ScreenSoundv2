using ScreenSound.Modelos;

namespace ScreenSound.Menus;

internal class RegistrarArtista : Menu
{
    internal override void Executar(Dictionary<string, Artista> artistasRegistrados)
    {
        base.Executar(artistasRegistrados);
        ExibirTituloDaOpcao(@"
███╗░░██╗░█████╗░██╗░░░██╗░█████╗░  ░█████╗░██████╗░████████╗██╗░██████╗████████╗░█████╗░
████╗░██║██╔══██╗██║░░░██║██╔══██╗  ██╔══██╗██╔══██╗╚══██╔══╝██║██╔════╝╚══██╔══╝██╔══██╗
██╔██╗██║██║░░██║╚██╗░██╔╝██║░░██║  ███████║██████╔╝░░░██║░░░██║╚█████╗░░░░██║░░░███████║
██║╚████║██║░░██║░╚████╔╝░██║░░██║  ██╔══██║██╔══██╗░░░██║░░░██║░╚═══██╗░░░██║░░░██╔══██║
██║░╚███║╚█████╔╝░░╚██╔╝░░╚█████╔╝  ██║░░██║██║░░██║░░░██║░░░██║██████╔╝░░░██║░░░██║░░██║
╚═╝░░╚══╝░╚════╝░░░░╚═╝░░░░╚════╝░  ╚═╝░░╚═╝╚═╝░░╚═╝░░░╚═╝░░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝");
        Console.Write("Digite o nome do artista que deseja registrar: ");
        string nomeDoArtista = Console.ReadLine()!;
        Artista artista = new(nomeDoArtista);
        artistasRegistrados.Add(nomeDoArtista, artista);
        Console.WriteLine($"A banda {nomeDoArtista} foi registrada com sucesso!");
        Thread.Sleep(4000);
        Console.Clear();
    }
}
