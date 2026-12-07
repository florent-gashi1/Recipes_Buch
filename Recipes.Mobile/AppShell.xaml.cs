using Recipes.Mobile.Navigation;

namespace Recipes.Mobile;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		// Routing: name → page. Shell creates the page through DI when we navigate to the name.
		Routing.RegisterRoute(Routes.RecipeDetail, typeof(RecipeDetailPage));
		Routing.RegisterRoute(Routes.About, typeof(AboutPage));   // Navigation 2
	}
}
