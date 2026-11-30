using Recipes.Client.Core.Models;

namespace Recipes.Client.Core.Services;

// DI: one implementation of IRecipeService with hard-coded demo data.
// Later (Chapter 10) another implementation can load from an API, without changing the ViewModels.
public class DemoRecipeService : IRecipeService
{
    private const int NumberOfDemoRecipes = 2000;

    private static readonly string[] DemoTitles =
    {
        "Caesar Salad", "Spaghetti Carbonara", "Chicken Curry", "Rösti", "Fondue",
        "Pancakes", "Tomato Soup", "Risotto", "Falafel", "Apple Pie"
    };

    private readonly List<RecipeSummary> _recipes = CreateDemoRecipes();

    public IReadOnlyList<RecipeSummary> GetRecipes() => _recipes;

    public RecipeSummary? GetRecipe(string id) => _recipes.FirstOrDefault(recipe => recipe.Id == id);

    private static List<RecipeSummary> CreateDemoRecipes()
    {
        var recipes = new List<RecipeSummary>();
        for (var i = 0; i < NumberOfDemoRecipes; i++)
        {
            var number = i + 1;
            var title = $"{DemoTitles[i % DemoTitles.Length]} #{number}";
            recipes.Add(new RecipeSummary($"recipe-{number}", title));
        }
        return recipes;
    }
}
