using Recipes.Client.Core.ViewModels;

namespace Recipes.Mobile;

// View: only displays, all data comes from the ViewModel through bindings
public class RecipeDetailPage : ContentPage
{
    // DI: the ViewModel is injected, the page doesn't create it with "new"
    public RecipeDetailPage(RecipeDetailViewModel viewModel)
    {
        // Binding: shows RecipeDetailViewModel.Title
        var titleLabel = new Label { FontSize = 22, FontAttributes = FontAttributes.Bold };
        titleLabel.SetBinding(Label.TextProperty, nameof(RecipeDetailViewModel.Title));

        // Binding: the label shows the servings, the stepper changes them
        var servingsLabel = new Label { VerticalOptions = LayoutOptions.Center };
        servingsLabel.SetBinding(Label.TextProperty,
            new Binding("IngredientsList.NumberOfServings", stringFormat: "Number of servings: {0}"));

        var servingsStepper = new Stepper { Minimum = 1, Maximum = 8 };
        servingsStepper.SetBinding(Stepper.ValueProperty, "IngredientsList.NumberOfServings");

        // BindableLayout: one row per ingredient
        var ingredientsList = new VerticalStackLayout { Spacing = 10 };
        ingredientsList.SetBinding(BindableLayout.ItemsSourceProperty, "IngredientsList.Ingredients");
        BindableLayout.SetItemTemplate(ingredientsList, new DataTemplate(CreateIngredientRow));

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 20,
                Spacing = 15,
                Children =
                {
                    titleLabel,
                    new HorizontalStackLayout { Spacing = 10, Children = { servingsLabel, servingsStepper } },
                    new Label { Text = "Ingredients", FontAttributes = FontAttributes.Bold },
                    ingredientsList
                }
            }
        };

        BindingContext = viewModel;
    }

    // DataTemplate: one ingredient, e.g. "Parmesan: 50 g"
    private static View CreateIngredientRow()
    {
        var nameLabel = new Label { FontAttributes = FontAttributes.Bold };
        nameLabel.SetBinding(Label.TextProperty,
            new Binding(nameof(RecipeIngredientViewModel.IngredientName), stringFormat: "{0}:"));

        var amountLabel = new Label();
        amountLabel.SetBinding(Label.TextProperty,
            new Binding(nameof(RecipeIngredientViewModel.DisplayAmount), stringFormat: "{0:0.##}"));

        var measurementLabel = new Label();
        measurementLabel.SetBinding(Label.TextProperty, nameof(RecipeIngredientViewModel.Measurement));

        return new HorizontalStackLayout { Spacing = 5, Children = { nameLabel, amountLabel, measurementLabel } };
    }
}
