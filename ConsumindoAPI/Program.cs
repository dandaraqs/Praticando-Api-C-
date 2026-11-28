using ScreenSound.Models;
using System.Text.Json;
using ScreenSound.Filtros;
using ScreenSound.Modelos;

using (HttpClient cliente = new HttpClient())
{
    try
    {
            string resposta = await cliente.GetStringAsync("https://guilhermeonrails.github.io/api-csharp-songs/songs.json");
            var musicas = JsonSerializer.Deserialize<List<Musica>>(resposta)!;
            var musicasPreferidasDandara = new MusicasPreferidas("Dandara");
            musicasPreferidasDandara.AdicionarMusicasFavoritas(musicas[2]);
            musicasPreferidasDandara.AdicionarMusicasFavoritas(musicas[123]);
            musicasPreferidasDandara.AdicionarMusicasFavoritas(musicas[99]);
            musicasPreferidasDandara.AdicionarMusicasFavoritas(musicas[786]);
            musicasPreferidasDandara.AdicionarMusicasFavoritas(musicas[1980]);
            LinqFilter.FiltrarMusicaTonalidadeDoSustenido(musicas);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Temos um problema: {ex.Message}");
    }
}