using ScreenSound.Modelos;
namespace ScreenSound.Menus;

internal class AvaliarAlbum : Menu
{
    internal override void Executar(Dictionary<string, Artista> artistasRegistrados)
    {
        base.Executar(artistasRegistrados);
        ExibirTituloDaOpcao(@"
░█████╗░██╗░░░██╗██╗░░░░░██╗░█████╗░██████╗░  ░█████╗░██╗░░░░░██████╗░██╗░░░██╗███╗░░░███╗
██╔══██╗██║░░░██║██║░░░░░██║██╔══██╗██╔══██╗  ██╔══██╗██║░░░░░██╔══██╗██║░░░██║████╗░████║
███████║╚██╗░██╔╝██║░░░░░██║███████║██████╔╝  ███████║██║░░░░░██████╦╝██║░░░██║██╔████╔██║
██╔══██║░╚████╔╝░██║░░░░░██║██╔══██║██╔══██╗  ██╔══██║██║░░░░░██╔══██╗██║░░░██║██║╚██╔╝██║
██║░░██║░░╚██╔╝░░███████╗██║██║░░██║██║░░██║  ██║░░██║███████╗██████╦╝╚██████╔╝██║░╚═╝░██║
╚═╝░░╚═╝░░░╚═╝░░░╚══════╝╚═╝╚═╝░░╚═╝╚═╝░░╚═╝  ╚═╝░░╚═╝╚══════╝╚═════╝░░╚═════╝░╚═╝░░░░░╚═╝");
        Console.Write("Digite o nome do artista: ");
        string nomeDoArtista = Console.ReadLine()!;
        if (artistasRegistrados.ContainsKey(nomeDoArtista))
        {
            Artista artista = artistasRegistrados[nomeDoArtista];
            Console.Write("Qual álbum que deseja avaliar: ");
            string nomeDoAlbum = Console.ReadLine()!;
            if (artista.Albuns.Any(a => a.Nome.Equals(nomeDoAlbum)))
            {
                Album album = artista.Albuns.First(a => a.Nome.Equals(nomeDoAlbum));
                Console.Write($"Qual a nota que a banda {nomeDoAlbum}: ");
                Avaliacao nota = Avaliacao.Parse(Console.ReadLine()!);
                album.AdicionarNota(nota);
                Console.WriteLine($"\nA nota {nota.Nota} foi registrada com sucesso para {nomeDoAlbum}");
                Thread.Sleep(2000);
                Console.Clear();
            } else
            {
                Console.WriteLine($"\nO álbum {nomeDoAlbum} não foi encontrado!");
                Console.WriteLine("Digite uma tecla para voltar ao menu principal");
                Console.ReadKey();
                Console.Clear();
            }

        }
        else
        {
            Console.WriteLine($"\nA banda {nomeDoArtista} não foi encontrada!");
            Console.WriteLine("Digite uma tecla para voltar ao menu principal");
            Console.ReadKey();
            Console.Clear();
        }

    }
}
