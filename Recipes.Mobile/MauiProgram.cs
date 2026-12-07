using Microsoft.Extensions.Logging;
using Recipes.Client.Core.Navigation;
using Recipes.Client.Core.Services;
using Recipes.Client.Core.ViewModels;
using Recipes.Mobile.Navigation;

namespace Recipes.Mobile;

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
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		// DI: "if someone needs the interface on the left, create the class on the right"
		//   Singleton → created once, everyone gets the same object
		//   Transient → created new every time

		// Services (the container does "new RecipeService()" for us)
		builder.Services.AddSingleton<IRecipeService, RecipeService>();
		builder.Services.AddSingleton<INavigationService, NavigationService>();

		// Pages + ViewModels
		builder.Services.AddTransient<RecipesOverviewPage>();
		builder.Services.AddTransient<RecipesOverviewViewModel>();
		builder.Services.AddTransient<RecipeDetailPage>();
		builder.Services.AddTransient<RecipeDetailViewModel>();
		builder.Services.AddTransient<AboutPage>();        // Navigation 2
		builder.Services.AddTransient<AboutViewModel>();   // Navigation 2

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
