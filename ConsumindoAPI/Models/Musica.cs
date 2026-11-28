using System.Text.Json.Serialization;

namespace ScreenSound.Models;

public class Musica
{
    [JsonPropertyName("song")]
    public string? Nome {get; set;}
    [JsonPropertyName("artist")]
    public string? Artista {get; set;}
    [JsonPropertyName("duration_ms")]
    public int Duracao {get; set;}
    [JsonPropertyName("genre")]
    public string? Genero {get; set;}
    [JsonPropertyName("key")]
    public int Tonalidade {get;}

    public void ExibirDetalhesDaMusica()
    {   List<string> Tonalidades = ["C", "C#", "D", "D#", "E", "F"];
        Console.WriteLine($"Artista: {Artista}");
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Duração em segundos: {Duracao/1000}");
        Console.WriteLine($"Gênero Musical: {Genero}");
        Console.WriteLine($"Tonalidade: {Tonalidades[Tonalidade]}");
    }
}