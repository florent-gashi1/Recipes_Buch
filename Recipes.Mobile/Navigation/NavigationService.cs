using Recipes.Client.Core.Navigation;

namespace Recipes.Mobile.Navigation;

// Navigation: the Shell implementation of INavigationService.
// This is the ONLY place that knows about Shell.Current.GoToAsync.
public class NavigationService : INavigationService
{
    public async Task GoToRecipeDetail(string recipeId)
    {
        // 1. Shell opens the page registered for this route (page + ViewModel come from DI)
        await Shell.Current.GoToAsync(Routes.RecipeDetail);

        // 2. Passing parameters: if the new page's ViewModel wants parameters, give them to it
        if (Shell.Current.CurrentPage?.BindingContext is INavigationParameterReceiver receiver)
            await receiver.OnNavigatedTo(new Dictionary<string, object> { { "id", recipeId } });
    }

    // Navigation 2: only open the page, no parameters to pass
    public async Task GoToAbout()
    {
        await Shell.Current.GoToAsync(Routes.About);
    }
}
