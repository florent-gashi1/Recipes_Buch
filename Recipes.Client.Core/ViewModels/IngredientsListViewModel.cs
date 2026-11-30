using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Recipes.Client.Core.Messages;

namespace Recipes.Client.Core.ViewModels;

public class IngredientsListViewModel : ObservableObject
{
    private int _numberOfServings = 4;

    public int NumberOfServings
    {
        get => _numberOfServings;
        set
        {
            if (SetProperty(ref _numberOfServings, value))
            {
                // Messaging: just announce the change, the ingredients react themselves
                WeakReferenceMessenger.Default.Send(new ServingsChangedMessage(value));
            }
        }
    }

    // BindableLayout: ItemsSource for the ingredients list
    public List<RecipeIngredientViewModel> Ingredients { get; } = new()
    {
        new("Romaine lettuce", 1, "head"),
        new("Parmesan", 50, "g"),
        new("Croutons", 100, "g"),
        new("Olive oil", 4, "tbsp"),
        new("Lemon juice", 2, "tbsp"),
        new("Garlic", 1, "clove"),
        new("Anchovy fillets", 4, "pcs"),
    };
}
