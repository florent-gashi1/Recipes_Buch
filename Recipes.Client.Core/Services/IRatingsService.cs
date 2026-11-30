using Recipes.Client.Core.Models;

namespace Recipes.Client.Core.Services;

// DI: loads the ratings of a recipe.
public interface IRatingsService
{
    Task<IReadOnlyList<RatingDto>> LoadRatings(string recipeId);
}
