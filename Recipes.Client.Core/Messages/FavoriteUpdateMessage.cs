namespace Recipes.Client.Core.Messages;

// Messaging: "recipe X is now a favorite / not a favorite anymore"
public class FavoriteUpdateMessage
{
    public string RecipeId { get; }
    public bool IsFavorite { get; }

    public FavoriteUpdateMessage(string recipeId, bool isFavorite)
    {
        RecipeId = recipeId;
        IsFavorite = isFavorite;
    }
}
