using Recipes.Client.Core.ViewModels;

namespace Recipes.Mobile;

public class RecipeDetailPage : ContentPage
{
    // DI: the ViewModel is injected, the page doesn't create it with "new".
    public RecipeDetailPage(RecipeDetailViewModel viewModel)
    {
        var titleLabel = new Label
        {
            FontAttributes = FontAttributes.Bold,
            FontSize = 22
        };
        titleLabel.SetBinding(
            Label.TextProperty,
            nameof(RecipeDetailViewModel.Title),
            BindingMode.OneWay);

        var servingsLabel = new Label
        {
            Margin = new Thickness(10, 0),
            FontAttributes = FontAttributes.Bold,
            VerticalOptions = LayoutOptions.Center
        };
        servingsLabel.SetBinding(
            Label.TextProperty,
            "IngredientsList.NumberOfServings",
            BindingMode.OneWay);

        var servingsStepper = new Stepper { Minimum = 1, Maximum = 8 };
        servingsStepper.SetBinding(
            Stepper.ValueProperty,
            "IngredientsList.NumberOfServings",
            BindingMode.TwoWay);

        var servingsSection = new HorizontalStackLayout
        {
            Padding = 10,
            Children =
            {
                new Label { Text = "Number of servings:", VerticalOptions = LayoutOptions.Center },
                servingsLabel,
                servingsStepper
            }
        };

        // Collections: the ingredients list
        var ingredientsSection = CreateIngredientsSection();

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 10,
                Children =
                {
                    titleLabel, servingsSection,
                    ingredientsSection
                }
            }
        };

        BindingContext = viewModel;
    }

    // BindableLayout: ingredients list
    private static View CreateIngredientsSection()
    {
        var ingredientsStack = new VerticalStackLayout { Margin = new Thickness(0, 10), Spacing = 10 };

        // BindableLayout: ItemsSource (what to show)
        ingredientsStack.SetBinding(
            BindableLayout.ItemsSourceProperty,
            "IngredientsList.Ingredients",
            BindingMode.OneTime);

        // BindableLayout: ItemTemplate (how one item looks)
        BindableLayout.SetItemTemplate(ingredientsStack, new DataTemplate(CreateIngredientRow));

        return new VerticalStackLayout
        {
            Padding = 10,
            Children =
            {
                new Label
                {
                    Text = "Ingredients", FontAttributes = FontAttributes.Italic | FontAttributes.Bold, FontSize = 16
                },
                ingredientsStack
            }
        };
    }

    // DataTemplate: one ingredient row, BindingContext = one ingredient
    private static View CreateIngredientRow()
    {
        var nameLabel = new Label
            { FontAttributes = FontAttributes.Bold, FontSize = 16, VerticalOptions = LayoutOptions.Center };
        nameLabel.SetBinding(Label.TextProperty, new Binding(
            nameof(RecipeIngredientViewModel.IngredientName), BindingMode.OneTime, stringFormat: "{0}:"));

        var amountLabel = new Label { VerticalOptions = LayoutOptions.Center };
        amountLabel.SetBinding(Label.TextProperty, new Binding(
            nameof(RecipeIngredientViewModel.DisplayAmount), BindingMode.OneWay, stringFormat: "{0:0.##}"));

        var measurementLabel = new Label { VerticalOptions = LayoutOptions.Center };
        measurementLabel.SetBinding(Label.TextProperty,
            nameof(RecipeIngredientViewModel.Measurement), BindingMode.OneTime);

        return new HorizontalStackLayout
        {
            Spacing = 5,
            Children = { nameLabel, amountLabel, measurementLabel }
        };
    }
}