using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using PrismAndroidBackButtonRepro.Abstractions;
using PrismAndroidBackButtonRepro.Models;
using PrismAndroidBackButtonRepro.ObjectModel;

namespace PrismAndroidBackButtonRepro.ViewModels;

public partial class MoviesListViewModel : BaseViewModel
{
    public ObservableRangeCollection<MovieDisplayItem> Movies { get; } = [];

    public MoviesListViewModel(
        ILogger<MoviesListViewModel> logger,
        IMoviesService moviesService,
        INavigationService navigationService)
        : base(logger, navigationService)
    {
        Movies.AddRange(moviesService.GetMovies());
    }
    
    [RelayCommand]
    private async Task OnShowMovie(MovieDisplayItem? movie)
    {
        if (movie is null)
        {
            Logger.LogWarning("Movie was null");
            return;
        }

        await NavigationService.CreateBuilder()
            .AddNavigationPage(true)
            .AddSegment<MovieDetailsViewModel>()
            .AddParameter(MovieDetailsViewModel.MovieParameter, movie)
            .NavigateAsync();
    }
}