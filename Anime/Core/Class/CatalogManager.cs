using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace DefaultNamespace;

public class CatalogManager : IDisposable
{
    private static CatalogManager? _istanza;
    public List<Anime> AnimeDisponibili = new List<Anime>();
    public NotificaStreaming? CanaleNotifiche;

    private readonly StreamWriter _logWriter;
    private IntPtr _nativeBuffer;
    private bool _disposed = false;

    private CatalogManager()
    {
        _logWriter = new StreamWriter(
            new FileStream("catalogo.log", FileMode.Append, FileAccess.Write, FileShare.ReadWrite));
        _nativeBuffer = Marshal.AllocHGlobal(1024);
    }

    public static CatalogManager Istanza
    {
        get
        {
            return _istanza ??= new CatalogManager();
        }
    }

    public List<Anime> Filtra(FiltroAnime criterio)
    {
        return AnimeDisponibili.Where(a => criterio(a)).ToList();
    }

    public void AggiungiAnime(Anime a)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(CatalogManager));

        AnimeDisponibili.Add(a);
        _logWriter.WriteLine($"Aggiunto: {a.Titolo}");
        _logWriter.Flush();
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
            return;

        if (disposing)
        {
            _logWriter.Dispose();
        }

        if (_nativeBuffer != IntPtr.Zero)
        {
            Marshal.FreeHGlobal(_nativeBuffer);
            _nativeBuffer = IntPtr.Zero;
        }

        _disposed = true;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    ~CatalogManager()
    {
        Dispose(false);
    }
}
