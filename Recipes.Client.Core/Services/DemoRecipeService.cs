using Recipes.Client.Core.Models;

namespace Recipes.Client.Core.Services;

// DI: fills the methods of IRecipeService with test data (there is no real API yet).
public class DemoRecipeService : IRecipeService
{
    // The test data
    private readonly List<RecipeSummary> _recipes = new()
    {
        new RecipeSummary("recipe-1", "Caesar Salad"),
        new RecipeSummary("recipe-2", "Spaghetti Carbonara"),
        new RecipeSummary("recipe-3", "Chicken Curry"),
        new RecipeSummary("recipe-4", "Rösti"),
        new RecipeSummary("recipe-5", "Fondue"),
        new RecipeSummary("recipe-6", "Pancakes"),
        new RecipeSummary("recipe-7", "Tomato Soup"),
        new RecipeSummary("recipe-8", "Risotto"),
        new RecipeSummary("recipe-9", "Falafel"),
        new RecipeSummary("recipe-10", "Apple Pie"),
    };

    // Method 1 from the interface: all recipes
    public IReadOnlyList<RecipeSummary> GetRecipes() => _recipes;

    // Method 2 from the interface: the recipe with this id
    public RecipeSummary? GetRecipe(string id) => _recipes.FirstOrDefault(recipe => recipe.Id == id);
}
