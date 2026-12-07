namespace Recipes.Client.Core.ViewModels;

// Navigation 2: ViewModel of the info page.
// No INavigationParameterReceiver, because this page doesn't need any parameters.
public class AboutViewModel
{
    public string AppName => "Recipes App";
    public string Description => "Learning project for the MVVM pattern in .NET MAUI.";
}
