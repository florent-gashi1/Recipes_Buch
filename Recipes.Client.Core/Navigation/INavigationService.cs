namespace Recipes.Client.Core.Navigation;

// Navigation: the ViewModel only says WHERE to go. HOW (Shell) is hidden in the implementation.
public interface INavigationService
{
    Task GoToRecipeDetail(string recipeId);

    // Navigation 2: info page, without parameters
    Task GoToAbout();
}
