using ScreenSound.Models;
namespace ScreenSound.Filtros;

internal class LinqFilter
{
    public static void FiltrarTodosOsGenerosMusicais(List<Musica> musicas)
    {
        var todosOsGenerosMusicais = musicas.Select(generos => generos.Genero)
                                            .Distinct()
                                            .ToList();
        foreach(var genero in todosOsGenerosMusicais)
        {
            Console.WriteLine($"-- {genero}");
        }
    }
    
    public static void FiltrarPorGeneroMusical(List<Musica> musicas, string generoMusical)
    {
        var artistasFiltradosPorGeneroMusical = musicas.Where(musica => musica.Genero!.Contains(generoMusical))
                                                        .Select(musica => musica.Artista)
                                                        .Distinct();
        Console.WriteLine($"Exibindo os artistas do gênero {generoMusical}");
        foreach(var artista in artistasFiltradosPorGeneroMusical)
        {
            Console.WriteLine($"-- {artista}");
        }
    }

    public static void FiltrarMusicaArtista(List<Musica> musicas, string artista)
    {
        var musicasDoArtista = musicas.Where(musica => musica.Artista!.Equals(artista))
                                       .Distinct()
                                       .ToList();
        Console.WriteLine(artista);
        foreach(var musica in musicasDoArtista)
        {
            Console.WriteLine($"-- {musica.Nome}");
        }
    }

    public static void FiltrarMusicaTonalidade(List<Musica> musicas, string tonalidade)
    {
        var musicasNaTonalidade = musicas.Where(musica => musica.Tonalidade.Equals(tonalidade)).Distinct().ToList();
        Console.WriteLine($"Músicas na tonalidade {tonalidade}:");
        foreach(var musica in musicasNaTonalidade)
        {
            Console.WriteLine(musica.Nome);
        }
    }

    public static void FiltrarMusicaTonalidadeDoSustenido(List<Musica> musicas)
    {
        var musicasDoSustenido = musicas.Where(musica => musica.Key == 2).Select(musica => musica.Nome).ToList();
        Console.WriteLine($"Músicas na tonalidade C#:");
        foreach(var musica in musicasDoSustenido)
        {
            Console.WriteLine(musica);
        }
    }

}