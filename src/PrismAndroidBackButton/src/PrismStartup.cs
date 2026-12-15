using Microsoft.Extensions.Logging;
using PrismAndroidBackButtonRepro.Pages;
using PrismAndroidBackButtonRepro.ViewModels;

namespace PrismAndroidBackButtonRepro;

internal static class PrismStartup
{
    public static void Configure(PrismAppBuilder builder)
    {
        builder.RegisterTypes(RegisterTypes)
            .AddGlobalNavigationObserver((container, context) =>
            {
                context.Subscribe(x => GlobalNavigationHandler(x, container));
            })
            .CreateWindow(nav => nav.CreateBuilder()
                .AddNavigationPage()
                .AddSegment<MainViewModel>());
    }

    private static void RegisterTypes(IContainerRegistry containerRegistry)
    {
        containerRegistry.RegisterForNavigation<MainPage, MainViewModel>();
    }
    
    private static void GlobalNavigationHandler(NavigationRequestContext context, IContainerProvider container)
	{
		// ReSharper disable once ContextualLoggerProblem
		var logger = container.Resolve<ILogger<PageNavigationService>>();

		if (context.Type == NavigationRequestType.Navigate)
		{
			logger.LogDebug("Navigation occurred: {NavigationUri}", context.Uri);
		}
		else
		{
			logger.LogDebug("Navigation occurred: {NavigationType}", context.Type);
		}

		var status = context.Cancelled 
			? "Cancelled" 
			: context.Result.Success 
				? "Success" 
				: "Failed";

		logger.LogDebug("Navigation result: {Status}", status);

		if (context.Cancelled)
		{
			logger.LogDebug("Navigation was cancelled");
			return;
		}

		if (!context.Result.Success)
		{
			logger.LogError(context.Result.Exception, "Navigation failed to destination: {NavigationUri}", context.Uri);

			try
			{
				var message = context.Result?.Exception?.ToString() ?? "Navigation failed for an unknown reason";

				var rootPage = Application.Current?.Windows.FirstOrDefault()?.Page;

				if (rootPage is null)
				{
					logger.LogWarning("Unable to retrieve root window page to display navigation error");
					return;
				}

				rootPage.Dispatcher.DispatchAsync(async () =>
				{
					await rootPage.DisplayAlertAsync("Navigation failed", message, "Ok");
				});
			}
			catch (Exception ex)
			{
				logger.LogError(ex, "An exception occurred showing alert after failed navigation");
			}
		}
	}
}
