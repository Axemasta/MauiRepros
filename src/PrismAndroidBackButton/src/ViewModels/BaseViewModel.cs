namespace PrismAndroidBackButtonRepro.ViewModels;

public class BaseViewModel(INavigationService navigationService) : BindableBase
{
    protected INavigationService NavigationService { get; } = navigationService;
}