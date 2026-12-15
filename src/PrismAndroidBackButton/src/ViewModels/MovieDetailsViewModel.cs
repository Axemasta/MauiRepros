using Microsoft.Extensions.Logging;
using PrismAndroidBackButtonRepro.Models;

namespace PrismAndroidBackButtonRepro.ViewModels;

public class MovieDetailsViewModel : BaseViewModel, IInitialize
{
    public const string MovieParameter = "Movie";

    private MovieDisplayItem? movie;

    public MovieDetailsViewModel(ILogger<MovieDetailsViewModel> logger, INavigationService navigationService)
        : base(logger, navigationService)
    {
        CloseCommand = new DelegateCommand(async () => await NavigationService.GoBackAsync());
        ReviewCommand = new DelegateCommand(async () => await NavigationService.CreateBuilder()
            .AddNavigationPage(true)
            .AddSegment<ReviewViewModel>()
            .NavigateAsync());
    }

    public MovieDisplayItem? Movie
    {
        get => movie;
        private set => SetProperty(ref movie, value);
    }

    public DelegateCommand CloseCommand { get; }

    public DelegateCommand ReviewCommand { get; }

    public void Initialize(INavigationParameters parameters)
    {
        if (parameters.TryGetValue<MovieDisplayItem>(MovieParameter, out var value))
        {
            Movie = value;
        }
    }
}
