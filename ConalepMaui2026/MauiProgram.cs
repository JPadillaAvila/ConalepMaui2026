using ConalepMaui2026.ViewModels;
using Microsoft.Extensions.Logging;

namespace ConalepMaui2026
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
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();

            // 🔹 Servicios propios
            builder.Services.AddScoped<UsersViewModel>();
            builder.Services.AddScoped<UserService>();

            builder.Services.AddScoped<TokenService>();
            builder.Services.AddScoped<AuthService>();
            builder.Services.AddScoped<UserService>();

            // 🔹 HttpClient (OBLIGATORIO)
            builder.Services.AddScoped(sp =>
            {
                var handler = new HttpClientHandler
                {
                    ServerCertificateCustomValidationCallback =
                        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                };

                return new HttpClient(handler)
                {
#if WINDOWS
                    BaseAddress = new Uri("https://localhost:7050/"),
#elif ANDROID
                    BaseAddress = new Uri("https://10.0.2.2:7050/"),
#else
                    BaseAddress = new Uri("https://localhost:7050/"),
#endif
                };
            });

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
