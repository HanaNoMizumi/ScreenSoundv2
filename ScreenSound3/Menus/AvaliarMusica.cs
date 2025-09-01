using ScreenSound.Modelos;
namespace ScreenSound.Menus;

internal class AvaliarMusica : Menu
{
    internal override void Executar(Dictionary<string, Artista> artistasRegistrados)
    {
        base.Executar(artistasRegistrados);
        ExibirTituloDaOpcao(@"
░█████╗░██╗░░░██╗██╗░░░░░██╗░█████╗░██████╗░  ███╗░░░███╗██╗░░░██╗░██████╗██╗░█████╗░░█████╗░
██╔══██╗██║░░░██║██║░░░░░██║██╔══██╗██╔══██╗  ████╗░████║██║░░░██║██╔════╝██║██╔══██╗██╔══██╗
███████║╚██╗░██╔╝██║░░░░░██║███████║██████╔╝  ██╔████╔██║██║░░░██║╚█████╗░██║██║░░╚═╝███████║
██╔══██║░╚████╔╝░██║░░░░░██║██╔══██║██╔══██╗  ██║╚██╔╝██║██║░░░██║░╚═══██╗██║██║░░██╗██╔══██║
██║░░██║░░╚██╔╝░░███████╗██║██║░░██║██║░░██║  ██║░╚═╝░██║╚██████╔╝██████╔╝██║╚█████╔╝██║░░██║
╚═╝░░╚═╝░░░╚═╝░░░╚══════╝╚═╝╚═╝░░╚═╝╚═╝░░╚═╝  ╚═╝░░░░░╚═╝░╚═════╝░╚═════╝░╚═╝░╚════╝░╚═╝░░╚═╝");
        Console.Write("Digite o nome do artista: ");
        string nomeDoArtista = Console.ReadLine()!;
        if (artistasRegistrados.ContainsKey(nomeDoArtista))
        {
            Artista artista = artistasRegistrados[nomeDoArtista];
            Console.Write("Qual música que deseja avaliar: ");
            string nomeDaMusica = Console.ReadLine()!;
            if (artista.Musicas.Any(a => a.Nome.Equals(nomeDaMusica)))
            {
                Musica musica = artista.Musicas.First(a => a.Nome.Equals(nomeDaMusica));
                Console.Write($"\nQual a nota que o artista {nomeDaMusica}: ");
                Avaliacao nota = Avaliacao.Parse(Console.ReadLine()!);
                musica.AdicionarNota(nota);
                Console.WriteLine($"\nA nota {nota.Nota} foi registrada com sucesso para {nomeDaMusica}");
                Thread.Sleep(2000);
                Console.Clear();
            }
            else
            {
                Console.WriteLine($"\nA música {nomeDaMusica} não foi encontrado!");
                Console.WriteLine("Digite uma tecla para voltar ao menu principal");
                Console.ReadKey();
                Console.Clear();
            }
        }
        else
        {
            Console.WriteLine($"\nArtista {nomeDoArtista} não foi encontrado(a)!");
            Console.WriteLine("Digite uma tecla para voltar ao menu principal");
            Console.ReadKey();
            Console.Clear();
        }

    }
}
