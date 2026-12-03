using System.Collections.ObjectModel;
using System;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using CommunityToolkit.Mvvm.ComponentModel;
using DefaultNamespace;

namespace Anime.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public ObservableCollection<DefaultNamespace.Anime> Catalog { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CopertinaSelezionata))]
    private DefaultNamespace.Anime? selectedAnime;

    public Bitmap CopertinaSelezionata => CaricaCopertina(
        selectedAnime?.Id switch
        {
            "film-1" => "Il mio vicino totoro.jpg",
            "serie-1" => "Fullmetal Alchemist.jpg",
            "serie-2" => "Demon Slayer.jpg",
            _ => "Icon.png"
        });

    public MainViewModel()
    {
        Catalog = new ObservableCollection<DefaultNamespace.Anime>(CatalogManager.Istanza.AnimeDisponibili);
        SelectedAnime = Catalog.Count > 0 ? Catalog[0] : null;
    }

    private static Bitmap CaricaCopertina(string nomeFile)
    {
        var uri = new Uri($"avares://Anime/Assets/Covers/{nomeFile}");

        if (!AssetLoader.Exists(uri))
            uri = new Uri("avares://Anime/Assets/Icon.png");

        return new Bitmap(AssetLoader.Open(uri));
    }
}
