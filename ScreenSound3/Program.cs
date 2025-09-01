using ScreenSound.Menus;
using ScreenSound.Modelos;

Artista ado = new("Ado");
Artista redHot = new("Red Hot Chili Peppers");

ado.AdicionarNota(new Avaliacao(10));
ado.AdicionarNota(new Avaliacao(9));
ado.AdicionarNota(new Avaliacao(7));
redHot.AdicionarNota(new Avaliacao(10));
redHot.AdicionarNota(new Avaliacao(7));
ado.AdicionarNota(new Avaliacao(9));

Dictionary<string, Artista> artistasRegistrados = new();

artistasRegistrados.Add(ado.Nome, ado);
artistasRegistrados.Add(redHot.Nome, redHot);

Album albumDoRedHot = new Album("Californication", redHot)
{
    Lancamento = 1999,
};
Album byTheWayRH = new Album("By the way", redHot)
{
    Lancamento = 2001,
};
Album utattemitaAdo = new("Ado's Utattemita Album", ado)
{
    Lancamento = 2023,
};

albumDoRedHot.AdicionarNota(new(10));
albumDoRedHot.AdicionarNota(new(9));
albumDoRedHot.AdicionarNota(new(9));
byTheWayRH.AdicionarNota(new(10));
byTheWayRH.AdicionarNota(new(8));
byTheWayRH.AdicionarNota(new(10));

Musica musica1 = new Musica(ado, "Dried Flowers - Cover")
{
    Lancamento = 2023,
    Duracao = 289,
    Disponivel = true,
};
Musica musica2 = new Musica(redHot, "Californication")
{
    Lancamento = 1999,
    Duracao = 330,
    Disponivel = true,
};
Musica musica3 = new(ado, "kazarijyanainoyonamidawa") 
{
    Lancamento = 2023,
    Duracao = 253,
    Disponivel = true,
};
Musica musica4 = new Musica(redHot, "I Like Dirt")
{
    Lancamento = 1999,
    Duracao = 158,
    Disponivel = true,
};
Musica musica5 = new Musica(redHot, "Otherside")
{
    Lancamento = 1999,
    Duracao = 256,
    Disponivel = true,
};
Musica musica6 = new Musica(redHot, "Parallel Universe")
{
    Lancamento = 1999,
    Duracao = 270,
    Disponivel = true,
};
Musica musica7 = new Musica(redHot, "Around the World")
{
    Lancamento = 1999,
    Duracao = 239,
    Disponivel = true,
};
Musica musica8 = new Musica(redHot, "By the Way")
{
    Lancamento = 2002,
    Duracao = 217,
    Disponivel = true,
};
Musica musica9 = new Musica(redHot, "Universally Speaking")
{
    Lancamento = 2002,
    Duracao = 257,
    Disponivel = true,
};

ado.AdicionarAlbum(utattemitaAdo);
redHot.AdicionarAlbum(albumDoRedHot);
redHot.AdicionarAlbum(byTheWayRH);
redHot.AdiconarMusica(musica4, musica2, musica5, musica6, musica7, musica8, musica9);
ado.AdiconarMusica(musica1, musica3);
albumDoRedHot.AdicionarMusica(musica2, musica4, musica5, musica6, musica7);
byTheWayRH.AdicionarMusica(musica9, musica8);
utattemitaAdo.AdicionarMusica(musica1, musica3);

Dictionary<int, Menu> opcoes = new();
opcoes.Add(1, new RegistrarArtista());
opcoes.Add(2, new RegistrarAlbum());
opcoes.Add(3, new RegistrarMusica());
opcoes.Add(4, new MostrarArtistas());
opcoes.Add(5, new MenuAvaliar());
opcoes.Add(6, new AvaliarAlbum());
opcoes.Add(7, new AvaliarMusica());
opcoes.Add(8, new MenuExibirDetalhes());
opcoes.Add(0, new MenuSair());

void ExibirLogo()
{
    Console.WriteLine(@"

░██████╗░█████╗░██████╗░███████╗███████╗███╗░░██╗  ░██████╗░█████╗░██╗░░░██╗███╗░░██╗██████╗░
██╔════╝██╔══██╗██╔══██╗██╔════╝██╔════╝████╗░██║  ██╔════╝██╔══██╗██║░░░██║████╗░██║██╔══██╗
╚█████╗░██║░░╚═╝██████╔╝█████╗░░█████╗░░██╔██╗██║  ╚█████╗░██║░░██║██║░░░██║██╔██╗██║██║░░██║
░╚═══██╗██║░░██╗██╔══██╗██╔══╝░░██╔══╝░░██║╚████║  ░╚═══██╗██║░░██║██║░░░██║██║╚████║██║░░██║
██████╔╝╚█████╔╝██║░░██║███████╗███████╗██║░╚███║  ██████╔╝╚█████╔╝╚██████╔╝██║░╚███║██████╔╝
╚═════╝░░╚════╝░╚═╝░░╚═╝╚══════╝╚══════╝╚═╝░░╚══╝  ╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚══╝╚═════╝░
");
    Console.WriteLine("Boas vindas ao Screen Sound!");
}

void ExibirOpcoesMenu()
{
    Console.Clear();
    ExibirLogo();
    Console.WriteLine("\nDigite 1 para registrar um artista");
    Console.WriteLine("Digite 2 para registrar um álbum");
    Console.WriteLine("Digite 3 para registrar uma música");
    Console.WriteLine("Digite 4 para mostrar todos os artistas");
    Console.WriteLine("Digite 5 para avaliar uma artista");
    Console.WriteLine("Digite 6 para avaliar um álbum");
    Console.WriteLine("Digite 7 para avaliar uma música");
    Console.WriteLine("Digite 8 para exibir os detalhes de um artista");
    Console.WriteLine("Digite 0 para sair");

    Console.Write("\nDigite a sua opção: ");
    string opcaoEscolhida = Console.ReadLine()!;
    int opcaoEscolhidaNumerica = int.Parse(opcaoEscolhida);
    if (opcoes.ContainsKey(opcaoEscolhidaNumerica))
    {
        Menu menu = opcoes[opcaoEscolhidaNumerica];
        menu.Executar(artistasRegistrados);
        if (opcaoEscolhidaNumerica > 0) ExibirOpcoesMenu();
    } else
    {
        Console.WriteLine("Opção inválida");
        ExibirOpcoesMenu();
    }
}

ExibirOpcoesMenu();