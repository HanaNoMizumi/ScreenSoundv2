using ScreenSound.Modelos;

namespace ScreenSound.Menus
{
    internal class MenuAvaliar : Menu
    {

        internal override void Executar(Dictionary<string, Artista> artistasRegistrados)
        {
            base.Executar(artistasRegistrados);
            ExibirTituloDaOpcao(@"
░█████╗░██╗░░░██╗██╗░░░░░██╗░█████╗░██████╗░  ░█████╗░██████╗░████████╗██╗░██████╗████████╗░█████╗░
██╔══██╗██║░░░██║██║░░░░░██║██╔══██╗██╔══██╗  ██╔══██╗██╔══██╗╚══██╔══╝██║██╔════╝╚══██╔══╝██╔══██╗
███████║╚██╗░██╔╝██║░░░░░██║███████║██████╔╝  ███████║██████╔╝░░░██║░░░██║╚█████╗░░░░██║░░░███████║
██╔══██║░╚████╔╝░██║░░░░░██║██╔══██║██╔══██╗  ██╔══██║██╔══██╗░░░██║░░░██║░╚═══██╗░░░██║░░░██╔══██║
██║░░██║░░╚██╔╝░░███████╗██║██║░░██║██║░░██║  ██║░░██║██║░░██║░░░██║░░░██║██████╔╝░░░██║░░░██║░░██║
╚═╝░░╚═╝░░░╚═╝░░░╚══════╝╚═╝╚═╝░░╚═╝╚═╝░░╚═╝  ╚═╝░░╚═╝╚═╝░░╚═╝░░░╚═╝░░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝");
            Console.Write("Digite o nome da banda que deseja avaliar: ");
            string nomeDoArtista = Console.ReadLine()!;
            if (artistasRegistrados.ContainsKey(nomeDoArtista))
            {
                Artista artista = artistasRegistrados[nomeDoArtista];
                Console.Write($"Qual a nota que a banda {nomeDoArtista} merece: ");
                Avaliacao nota = Avaliacao.Parse(Console.ReadLine()!);
                artista.AdicionarNota(nota);
                Console.WriteLine($"\nA nota {nota.Nota} foi registrada com sucesso para a banda {nomeDoArtista}");
                Thread.Sleep(2000);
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
}
