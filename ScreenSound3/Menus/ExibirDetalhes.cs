using ScreenSound.Modelos;
namespace ScreenSound.Menus;

internal class MenuExibirDetalhes : Menu
{

    internal override void Executar(Dictionary<string, Artista> artistasRegistrados)
    {
            base.Executar(artistasRegistrados);
            ExibirTituloDaOpcao(@"
██████╗░███████╗████████╗░█████╗░██╗░░░░░██╗░░██╗███████╗░██████╗
██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██║░░░░░██║░░██║██╔════╝██╔════╝
██║░░██║█████╗░░░░░██║░░░███████║██║░░░░░███████║█████╗░░╚█████╗░
██║░░██║██╔══╝░░░░░██║░░░██╔══██║██║░░░░░██╔══██║██╔══╝░░░╚═══██╗
██████╔╝███████╗░░░██║░░░██║░░██║███████╗██║░░██║███████╗██████╔╝
╚═════╝░╚══════╝░░░╚═╝░░░╚═╝░░╚═╝╚══════╝╚═╝░░╚═╝╚══════╝╚═════╝░");
            Console.Write("Digite o nome do artista que deseja conhecer melhor: ");
            string nomeDoArtista = Console.ReadLine()!;
            if (artistasRegistrados.ContainsKey(nomeDoArtista))
            {
                Artista artista = artistasRegistrados[nomeDoArtista];
                double mediaArt = artista.Media;
                string mediaArtReduz = mediaArt.ToString("F" + 1);
                Console.WriteLine($"\nA média de {nomeDoArtista} é {artista.Media}.");
                Console.WriteLine("Discografia:");
                foreach(Album album in artista.Albuns)
                {
                    double mediaAlb = album.Media;
                    string mediaAlbReduz = mediaAlb.ToString("F" + 1);
                    Console.WriteLine($"\n{album.Nome} ({album.Lancamento}) -> {mediaAlbReduz}");
                    foreach(Musica musica in album.Musicas)
                    {
                        Console.WriteLine($"{musica.Nome}");
                    }
                    Console.WriteLine("\n");
                }
                Console.WriteLine("Digite uma tecla para votar ao menu principal");
                Console.ReadKey();
                Console.Clear();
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