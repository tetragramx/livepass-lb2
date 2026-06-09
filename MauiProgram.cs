using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Net.Http;

namespace LivePass;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		try
		{
			var builder = MauiApp.CreateBuilder();
			builder
				.UseMauiApp<App>()
				.ConfigureFonts(fonts =>
				{
					fonts.AddFont("SF-Pro-Display-Regular.otf", "SFProDisplay");
				});

			// Backend disabled for demo: use mock AuthApiService (no HttpClient)
			builder.Services.AddSingleton<AuthApiService>();

			// Register BookingState (static holder) - no DI instance necessary
			// builder.Services.AddSingleton<Services.BookingState>();

			builder.Services.AddMauiBlazorWebView();

#if DEBUG
			builder.Services.AddBlazorWebViewDeveloperTools();
			builder.Logging.AddDebug();
#endif

			return builder.Build();
		}
		catch (Exception ex)
		{
			Console.WriteLine($"CreateMauiApp error: {ex}");
			// rethrow so the runtime still surface the error, but logged to console
			throw;
		}
	}
}
