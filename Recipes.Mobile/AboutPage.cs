using Recipes.Client.Core.ViewModels;

namespace Recipes.Mobile;

// Navigation 2: the info page. Opened by NavigationService.GoToAbout()
public class AboutPage : ContentPage
{
    // DI: the ViewModel is injected
    public AboutPage(AboutViewModel viewModel)
    {
        Title = "Info";

        var nameLabel = new Label { FontSize = 22, FontAttributes = FontAttributes.Bold };
        nameLabel.SetBinding(Label.TextProperty, nameof(AboutViewModel.AppName));

        var descriptionLabel = new Label();
        descriptionLabel.SetBinding(Label.TextProperty, nameof(AboutViewModel.Description));

        Content = new VerticalStackLayout
        {
            Padding = 20,
            Spacing = 15,
            Children = { nameLabel, descriptionLabel }
        };

        BindingContext = viewModel;
    }
}
