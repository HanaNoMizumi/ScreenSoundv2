using ScreenSound.Modelos;

namespace ScreenSound.Modelos;

internal class Artista : IAvaliavel
{
    private List<Album> albuns = new();
    private List<Avaliacao> notas = new();
    private List<Musica> musicas = new();

    public Artista(string nome)
    {
        Nome = nome;
    }

    public string Nome { get; }
    public double Media
    {
        get
        {
            if (notas.Count == 0) return 0;
            else return notas.Average(a => a.Nota);
        }
    }
    public List<Album> Albuns => albuns;

    public void AdicionarAlbum(Album album)
    {
        albuns.Add(album);
    }

    public void AdicionarNota(Avaliacao nota)
    {
        notas.Add(nota);
    }

    public void ExibirDiscografia()
    {
        Console.WriteLine($"Discografia da banda {Nome}");
        foreach (Album album in albuns)
        {
            Console.WriteLine($"Álbum: {album.Nome} ({album.DuracaoTotal})");
        }
    }

    internal void AdiconarMusica(params Musica[] novasMusicas)
    {
        foreach (var musica in novasMusicas)
        {
            musicas.Add(musica);
        }
    }

    public IEnumerable<Album> Album => albuns;
    public IEnumerable<Musica> Musicas => musicas;
    public IEnumerable<Avaliacao> Notas => notas;
}