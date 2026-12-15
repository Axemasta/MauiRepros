using Microsoft.Extensions.Logging;

namespace PrismAndroidBackButtonRepro.ViewModels;

public class ReviewViewModel : BaseViewModel
{
    private string? reviewText;

    public ReviewViewModel(ILogger<ReviewViewModel> logger, INavigationService navigationService)
        : base(logger, navigationService)
    {
        CloseCommand = new DelegateCommand(async () => await NavigationService.GoBackAsync());
        SaveCommand = new DelegateCommand(async () => await NavigationService.GoBackAsync());
    }

    public string? ReviewText
    {
        get => reviewText;
        set
        {
            if (SetProperty(ref reviewText, value))
            {
                OnPropertyChanged(nameof(CharacterCount));
            }
        }
    }

    public string CharacterCount => $"{ReviewText?.Length ?? 0} characters";

    public DelegateCommand CloseCommand { get; }

    public DelegateCommand SaveCommand { get; }
}
