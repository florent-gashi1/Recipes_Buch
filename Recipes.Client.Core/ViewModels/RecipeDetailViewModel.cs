using CommunityToolkit.Mvvm.ComponentModel;
using Recipes.Client.Core.Navigation;
using Recipes.Client.Core.Services;

namespace Recipes.Client.Core.ViewModels;

// Navigation: receives the recipe id from the NavigationService (INavigationParameterReceiver)
public class RecipeDetailViewModel : ObservableObject, INavigationParameterReceiver
{
    private readonly IRecipeService _recipeService;

    private string _title = "";

    public string Title
    {
        get => _title;
        private set => SetProperty(ref _title, value);
    }

    public IngredientsListViewModel IngredientsList { get; } = new();

    // DI: the service is injected by the container
    public RecipeDetailViewModel(IRecipeService recipeService)
    {
        _recipeService = recipeService;
    }

    // empfänger von NavigateToSelectedDetail()
    public Task OnNavigatedTo(Dictionary<string, object> parameters)
    {
        if (parameters.TryGetValue("id", out var id) && id is string recipeId)
            LoadRecipe(recipeId);

        return Task.CompletedTask;
    }

    private void LoadRecipe(string recipeId)
    {
        Title = _recipeService.GetRecipe(recipeId)?.Title ?? "";
    }
}
