using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;

namespace OdevTakip
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>() // 1. ÖNCE BU OLACAK (Uygulamayı başlatır)
                .UseMauiCommunityToolkit() // 2. SONRA BU GELECEK (Toolkit'i ekler)
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            return builder.Build();
        }
    }
}
