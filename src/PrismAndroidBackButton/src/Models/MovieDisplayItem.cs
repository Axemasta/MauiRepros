using CommunityToolkit.Mvvm.ComponentModel;

namespace PrismAndroidBackButtonRepro.Models;

public partial class MovieDisplayItem : ObservableObject
{
    [ObservableProperty]
    public partial string Title { get; set; }
    
    [ObservableProperty]
    public partial string ThumbnailUrl { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ReleaseYear))]
    public partial DateTime ReleaseDate { get; set; }

    [ObservableProperty]
    public partial string Director { get; set; }

    [ObservableProperty]
    public partial string Genre { get; set; }

    /// <summary>Rating out of 5.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RatingDisplay))]
    public partial double Rating { get; set; }

    public int ReleaseYear => ReleaseDate.Year;

    public string RatingDisplay => $"{Rating:0.#}/5 ★";
}