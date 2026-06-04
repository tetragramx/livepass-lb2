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

			// Register the auth handler and create HttpClient using it (avoid AddHttpClient to keep dependencies minimal)
			//builder.Services.AddSingleton<AuthHeaderHandler>();
			builder.Services.AddScoped(sp =>
			{
				//var apiUrlLocal = Environment.GetEnvironmentVariable("LIVEPASS_API_URL");
				var apiUrlLocal = "http://localhost:5177/";
				/*
#if ANDROID
				apiUrlLocal ??= "http://10.0.2.2:5000/";
#elif IOS || MACCATALYST
				apiUrlLocal ??= "http://localhost:5177/";
#else
				apiUrlLocal ??= "https://api.yourdomain.com/";
#endif*/

				var handler = sp.GetRequiredService<AuthHeaderHandler>();
				// Ensure InnerHandler is set so DelegatingHandler can forward requests
				handler.InnerHandler = new HttpClientHandler();

				return new HttpClient(handler)
				{
					BaseAddress = new Uri(apiUrlLocal)
				};
			});

			builder.Services.AddScoped<AuthApiService>();
			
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
