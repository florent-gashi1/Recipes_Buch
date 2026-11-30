using Recipes.Client.Core.Models;

namespace Recipes.Client.Core.Services;

// DI: the ViewModels only know this interface, not where the recipes come from.
public interface IRecipeService
{
    IReadOnlyList<RecipeSummary> GetRecipes();
    RecipeSummary? GetRecipe(string id);
}
