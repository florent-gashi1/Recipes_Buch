using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Recipes.Client.Core.Services;

namespace Recipes.Client.Core.ViewModels;

public class RecipesOverviewViewModel : ObservableObject
{
    private const int DeselectDelayInMilliseconds = 300;

    private readonly IRecipeService _recipeService;
    private readonly IFavoritesService _favoritesService;
    private RecipeListItemViewModel? _selectedRecipe;
    private string _newRecipeTitle = "";
    private string _statusMessage = "";

    public ObservableCollection<RecipeListItemViewModel> Recipes { get; } = new();

    public RecipeListItemViewModel? SelectedRecipe
    {
        get => _selectedRecipe;
        set => SetProperty(ref _selectedRecipe, value);
    }

    public string NewRecipeTitle
    {
        get => _newRecipeTitle;
        set
        {
            if (SetProperty(ref _newRecipeTitle, value))
                AddRecipeCommand.NotifyCanExecuteChanged();
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public IAsyncRelayCommand NavigateToSelectedDetailCommand { get; }
    public IRelayCommand AddRecipeCommand { get; }
    public IRelayCommand<RecipeListItemViewModel> RemoveRecipeCommand { get; }

    // DI: the services are passed in (injected), the ViewModel doesn't create them with "new".
    public RecipesOverviewViewModel(IRecipeService recipeService, IFavoritesService favoritesService)
    {
        _recipeService = recipeService;
        _favoritesService = favoritesService;

        NavigateToSelectedDetailCommand = new AsyncRelayCommand(NavigateToSelectedDetail);
        AddRecipeCommand = new RelayCommand(AddRecipe, CanAddRecipe);
        RemoveRecipeCommand = new RelayCommand<RecipeListItemViewModel>(RemoveRecipe);

        LoadRecipes();
        UpdateStatusMessage();
    }

    private async Task NavigateToSelectedDetail()
    {
        if (SelectedRecipe is null)
            return;

        StatusMessage = $"You picked \"{SelectedRecipe.Title}\"";

        await Task.Delay(DeselectDelayInMilliseconds);
        SelectedRecipe = null;
    }

    private bool CanAddRecipe() => !string.IsNullOrWhiteSpace(NewRecipeTitle);

    private void AddRecipe()
    {
        var title = NewRecipeTitle.Trim();
        if (Recipes.Any(recipe => recipe.Title == title))
            return;

        Recipes.Add(new RecipeListItemViewModel(Guid.NewGuid().ToString(), title, isFavorite: false));
        NewRecipeTitle = "";
        UpdateStatusMessage();
    }

    private void RemoveRecipe(RecipeListItemViewModel? recipe)
    {
        if (recipe is null)
            return;

        Recipes.Remove(recipe);
        UpdateStatusMessage();
    }

    private void LoadRecipes()
    {
        foreach (var recipe in _recipeService.GetRecipes())
            Recipes.Add(new RecipeListItemViewModel(recipe.Id, recipe.Title, _favoritesService.IsFavorite(recipe.Id)));
    }

    private void UpdateStatusMessage()
        => StatusMessage = $"{Recipes.Count} recipes loaded";
}
