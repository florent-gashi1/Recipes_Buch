using Microsoft.Extensions.Logging;
using Recipes.Client.Core.Services;
using Recipes.Client.Core.ViewModels;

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

		// DI: register everything the container should be able to create.
		//   Singleton → one shared instance for the whole app
		//   Transient → a new instance every time it is requested

		// Services
		builder.Services.AddSingleton<IRecipeService, DemoRecipeService>();   // builds 2000 recipes → only once
		builder.Services.AddSingleton<IFavoritesService, FavoritesService>(); // keeps state → must be shared

		// Factory: RatingsService needs a file stream, the container can't create that itself
		builder.Services.AddSingleton<IRatingsService>(serviceProvider =>
			new RatingsService(FileSystem.OpenAppPackageFileAsync("ratings.json")));

		// Pages + ViewModels
		builder.Services.AddTransient<RecipesOverviewPage>();
		builder.Services.AddTransient<RecipesOverviewViewModel>();
		builder.Services.AddTransient<RecipeDetailPage>();
		builder.Services.AddTransient<RecipeDetailViewModel>();
		builder.Services.AddTransient<ReviewsPage>();
		builder.Services.AddTransient<RecipeRatingsDetailViewModel>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
