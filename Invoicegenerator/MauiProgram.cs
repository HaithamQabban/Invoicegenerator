using Microsoft.Extensions.Logging;

namespace invoicegenerator
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("LiberationSans-Regular.ttf", "LiberationSansRegular");
                    fonts.AddFont("LiberationSans-Bold.ttf", "LiberationSansBold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
