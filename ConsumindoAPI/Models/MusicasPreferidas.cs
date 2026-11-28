using ScreenSound.Models;


namespace ScreenSound.Modelos;

internal class MusicasPreferidas
{
    public string? Nome {get; set;}
    public List<Musica> ListaDeMusicasFavoritas;

    public MusicasPreferidas(string nome)
    {
        Nome = nome;
        ListaDeMusicasFavoritas = new List<Musica>();
    }
    
    public void AdicionarMusicasFavoritas(Musica musica)
    {
        ListaDeMusicasFavoritas.Add(musica);
    }

    public void ExibirMusicasFavoritas()
    {
        Console.WriteLine($"Essas são as músicas favoritas de {Nome}");
        foreach (Musica musica in ListaDeMusicasFavoritas)
        {
            Console.WriteLine($"--{musica.Nome}");
        }
    }
}