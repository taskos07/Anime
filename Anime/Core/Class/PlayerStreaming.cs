using System;

namespace DefaultNamespace;

public class PlayerStreaming
{
    public event EventHandler<RiproduzioneEventArgs>? RiproduzioneAvviata;

    public void AvviaRiproduzione(Anime anime)
    {
        var dati = new RiproduzioneEventArgs(anime.Titolo, DateTime.Now);
        RiproduzioneAvviata?.Invoke(this, dati);
    }
}