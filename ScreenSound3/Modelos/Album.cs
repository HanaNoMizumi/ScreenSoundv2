namespace ScreenSound.Modelos;

internal class Album : IAvaliavel
{
    private List<Musica> musicas = new List<Musica>();
    private List<Avaliacao> notas = new();

    public Album(string nome, Artista artista)
    {
        Nome = nome;
        Artista = artista;
    }

    public string Nome { get; }
    public Artista Artista { get; }
    public int Lancamento { get; set; }
    public int DuracaoTotal => musicas.Sum(m => m.Duracao);
    public List<Musica> Musicas => musicas;

    public double Media
    {
        get
        {
            if (notas.Count == 0) return 0;
            else return notas.Average(a => a.Nota);
        }
    }

    internal void AdicionarMusica(params Musica[] novasMusicas)
    {
        foreach (var musica in novasMusicas)
        {
            musicas.Add(musica);
        }
    }

    public void AdicionarNota(Avaliacao nota)
    {
        
        notas.Add(nota);
        
    }

    public void ExibirMusicasDoAlbum()
    {
        Console.WriteLine($"Lista de músicas do álbum {Nome}:\n");
        foreach (var musica in musicas)
        {
            Console.WriteLine($"Música: {musica.Nome}");
        }
        Console.WriteLine($"\nPara ouvir este álbum inteiro você precisa de {DuracaoTotal}");
    }

    public IEnumerable<Musica> Musica => musicas;
    public IEnumerable<Avaliacao> Notas => notas;
}