using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;

namespace PrismAndroidBackButtonRepro.ViewModels;

public class BaseViewModel(ILogger logger, INavigationService navigationService) : ObservableObject
{
    protected INavigationService NavigationService { get; } = navigationService;
    
    protected ILogger Logger { get; } = logger;
}