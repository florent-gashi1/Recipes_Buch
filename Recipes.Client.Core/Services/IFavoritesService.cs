namespace Recipes.Client.Core.Services;

// DI: everything about the user's favorite recipes.
public interface IFavoritesService
{
    bool IsFavorite(string recipeId);
    void Add(string recipeId);
    void Remove(string recipeId);
}
