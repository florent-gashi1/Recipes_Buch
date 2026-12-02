namespace Recipes.Client.Core.ViewModels;

// One row in the recipes list
public class RecipeListItemViewModel
{
    public string Id { get; }
    public string Title { get; }

    public RecipeListItemViewModel(string id, string title)
    {
        Id = id;
        Title = title;
    }
}
