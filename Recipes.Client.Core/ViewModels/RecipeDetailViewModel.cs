using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Recipes.Client.Core.Services;

namespace Recipes.Client.Core.ViewModels;

public class RecipeDetailViewModel : ObservableObject
{
    // Chapter 8 passes the id of the tapped recipe; until then always recipe-1.
    private const string DemoRecipeId = "recipe-1";

    private readonly IRecipeService _recipeService;
    private readonly IFavoritesService _favoritesService;
    private string _recipeId = "";

    private string _title = "";
    public string Title
    {
        get => _title;
        private set => SetProperty(ref _title, value);
    }

    private bool _isFavorite;
    public bool IsFavorite
    {
        get => _isFavorite;
        private set
        {
            if (SetProperty(ref _isFavorite, value))
                OnPropertyChanged(nameof(FavoriteButtonText));
        }
    }

    public string FavoriteButtonText => IsFavorite ? "★ Remove from favorites" : "☆ Add to favorites";

    public IRelayCommand ToggleFavoriteCommand { get; }

    public IngredientsListViewModel IngredientsList { get; } = new();

    private bool _showAllergenInformation;

    public bool ShowAllergenInformation
    {
        get => _showAllergenInformation;
        set => SetProperty(ref _showAllergenInformation, value);
    }

    // DI: both services are injected by the container
    public RecipeDetailViewModel(IRecipeService recipeService, IFavoritesService favoritesService)
    {
        _recipeService = recipeService;
        _favoritesService = favoritesService;

        ToggleFavoriteCommand = new RelayCommand(ToggleFavorite);

        LoadRecipe(DemoRecipeId);
    }

    private void LoadRecipe(string recipeId)
    {
        _recipeId = recipeId;
        Title = _recipeService.GetRecipe(recipeId)?.Title ?? "";
        IsFavorite = _favoritesService.IsFavorite(recipeId);
    }

    // The ViewModel only calls the service; the service sends the FavoriteUpdateMessage.
    private void ToggleFavorite()
    {
        if (IsFavorite)
            _favoritesService.Remove(_recipeId);
        else
            _favoritesService.Add(_recipeId);

        IsFavorite = !IsFavorite;
    }
}
