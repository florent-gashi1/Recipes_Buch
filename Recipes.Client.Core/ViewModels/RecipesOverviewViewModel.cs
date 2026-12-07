using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Recipes.Client.Core.Navigation;
using Recipes.Client.Core.Services;

namespace Recipes.Client.Core.ViewModels;

public class RecipesOverviewViewModel : ObservableObject
{
    private readonly IRecipeService _recipeService;
    private readonly INavigationService _navigationService;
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
    public IAsyncRelayCommand GoToAboutCommand { get; }   // Navigation 2
    public IRelayCommand AddRecipeCommand { get; }
    public IRelayCommand<RecipeListItemViewModel> RemoveRecipeCommand { get; }

    // DI: the services are passed in (injected), the ViewModel doesn't create them with "new".
    public RecipesOverviewViewModel(
        IRecipeService recipeService,
        INavigationService navigationService)
    {
        _recipeService = recipeService;
        _navigationService = navigationService;

        NavigateToSelectedDetailCommand = new AsyncRelayCommand(NavigateToSelectedDetail);
        GoToAboutCommand = new AsyncRelayCommand(_navigationService.GoToAbout);   // Navigation 2
        AddRecipeCommand = new RelayCommand(AddRecipe, CanAddRecipe);
        RemoveRecipeCommand = new RelayCommand<RecipeListItemViewModel>(RemoveRecipe);

        LoadRecipes();
        UpdateStatusMessage();
    }

    private async Task NavigateToSelectedDetail()
    {
        if (SelectedRecipe is null)
            return;

        // wird hier aufgerufen
        await _navigationService.GoToRecipeDetail(SelectedRecipe.Id);
        SelectedRecipe = null;
    }

    private bool CanAddRecipe() => !string.IsNullOrWhiteSpace(NewRecipeTitle);

    private void AddRecipe()
    {
        var title = NewRecipeTitle.Trim();
        if (Recipes.Any(recipe => recipe.Title == title))
            return;

        Recipes.Add(new RecipeListItemViewModel(Guid.NewGuid().ToString(), title));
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
            Recipes.Add(new RecipeListItemViewModel(recipe.Id, recipe.Title));
    }

    private void UpdateStatusMessage()
        => StatusMessage = $"{Recipes.Count} recipes loaded";
}
