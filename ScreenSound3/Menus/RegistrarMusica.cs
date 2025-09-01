using ScreenSound.Modelos;
namespace ScreenSound.Menus;

internal class RegistrarMusica : Menu
{
    internal override void Executar(Dictionary<string, Artista> artistasRegistrados)
    {
        base.Executar(artistasRegistrados);
        ExibirTituloDaOpcao(@"
███╗░░██╗░█████╗░██╗░░░██╗░█████╗░  ███╗░░░███╗██╗░░░██╗░██████╗██╗░█████╗░░█████╗░
████╗░██║██╔══██╗██║░░░██║██╔══██╗  ████╗░████║██║░░░██║██╔════╝██║██╔══██╗██╔══██╗
██╔██╗██║██║░░██║╚██╗░██╔╝███████║  ██╔████╔██║██║░░░██║╚█████╗░██║██║░░╚═╝███████║
██║╚████║██║░░██║░╚████╔╝░██╔══██║  ██║╚██╔╝██║██║░░░██║░╚═══██╗██║██║░░██╗██╔══██║
██║░╚███║╚█████╔╝░░╚██╔╝░░██║░░██║  ██║░╚═╝░██║╚██████╔╝██████╔╝██║╚█████╔╝██║░░██║
╚═╝░░╚══╝░╚════╝░░░░╚═╝░░░╚═╝░░╚═╝  ╚═╝░░░░░╚═╝░╚═════╝░╚═════╝░╚═╝░╚════╝░╚═╝░░╚═╝");
        Console.WriteLine();
        Console.WriteLine("\nQual o artista dessa música?");
        string nomeDoArtista = Console.ReadLine()!;
        if (artistasRegistrados.ContainsKey(nomeDoArtista))
        {
            Artista artista = artistasRegistrados[nomeDoArtista];
            Console.WriteLine("Qual o álbum dessa música?");
            string nomeAlbum = Console.ReadLine()!;
            if (artista.Albuns.Any(a => a.Nome.Equals(nomeAlbum)))
            {
                Album album = artista.Albuns.First(a => a.Nome.Equals(nomeAlbum));
                Console.WriteLine("\nQual o nome da música?");
                string musica = Console.ReadLine()!;
                Console.WriteLine("\nQual a duração em segundos?");
                int duracao = Console.Read()!;

                Console.WriteLine("Favor confirme as informções e então digite 1 para fazer o registro.");
                Console.WriteLine($"Música: {musica} do {album} de {artista}.");
                Console.WriteLine($"Duração: {duracao} segundos.");
                int confirmacao = Console.Read()!;
                if (confirmacao == 1)
                {
                    int musicaLanc = album.Lancamento;
                    Musica musicaReg = new Musica(artista, musica) { Duracao = duracao, Lancamento = musicaLanc, Disponivel = true, };
                    artista.AdiconarMusica(musicaReg);
                    album.AdicionarMusica(musicaReg);
                    Console.WriteLine("Registrada.");
                }
                else
                {
                    ExibirTituloDaOpcao("Cadastro cancelado");
                    Thread.Sleep(1000);
                    Executar(artistasRegistrados);
                }

            }
            else
            {
                Console.WriteLine("Album não existe");
            }
        }
        else
        {
            Console.WriteLine("O artista não consta registrado na plataforma.");
        }
        Console.WriteLine("\n1 - Retornar\nQualquer digito - Sair");
        int sairOp = Console.Read()!;
        if (sairOp == 1)
        {
            Thread.Sleep(500);
            Executar(artistasRegistrados);
        }
        else
        {
            Thread.Sleep(500);
        }
    }
}
