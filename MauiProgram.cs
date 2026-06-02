using Microsoft.Extensions.Logging;

namespace LivePass;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("SF-Pro-Display-Regular.otf", "SFProDisplay");
			});

		builder.Services.AddScoped(sp =>
			new HttpClient
			{
				BaseAddress = new Uri("http://localhost:5177/")
			});

		builder.Services.AddScoped<AuthApiService>();
		
		builder.Services.AddMauiBlazorWebView();

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
