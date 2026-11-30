using CommunityToolkit.Mvvm.Messaging;
using Recipes.Client.Core.Messages;

namespace Recipes.Client.Core.Services;

// DI: keeps the favorites in memory → must be registered as Singleton,
// otherwise every ViewModel would get its own (empty) copy.
public class FavoritesService : IFavoritesService
{
    private readonly HashSet<string> _favorites = new() { "recipe-1", "recipe-4", "recipe-7" };

    public bool IsFavorite(string recipeId) => _favorites.Contains(recipeId);

    public void Add(string recipeId)
    {
        if (_favorites.Add(recipeId))
        {
            // Messaging: a service can send messages too
            WeakReferenceMessenger.Default.Send(new FavoriteUpdateMessage(recipeId, true));
        }
    }

    public void Remove(string recipeId)
    {
        if (_favorites.Remove(recipeId))
        {
            // Messaging: tell everyone who listens that this recipe is no favorite anymore
            WeakReferenceMessenger.Default.Send(new FavoriteUpdateMessage(recipeId, false));
        }
    }
}
