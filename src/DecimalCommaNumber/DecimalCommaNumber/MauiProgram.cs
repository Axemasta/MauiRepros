using DecimalCommaNumber.Handlers;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Handlers;

namespace DecimalCommaNumber;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureMauiHandlers(_ =>
            {
                // Remove this mapper to reveal the issue!
                EntryHandler.Mapper.AppendToMapping("CultureDecimal", (handler, view) =>
                {
                    if (view.Keyboard != Keyboard.Numeric)
                    {
                        return;
                    }
                
                    handler.PlatformView.KeyListener = new DecimalKeyListener();
                });
            })
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}