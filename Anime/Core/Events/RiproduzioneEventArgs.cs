using System;

namespace DefaultNamespace;

public class RiproduzioneEventArgs : EventArgs
{
    public string Titolo { get; }
    public DateTime Orario { get; }

    public RiproduzioneEventArgs(string titolo, DateTime orario)
    {
        Titolo = titolo;
        Orario = orario;
    }
}