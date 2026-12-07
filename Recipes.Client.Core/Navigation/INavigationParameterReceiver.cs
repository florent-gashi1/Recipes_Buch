namespace Recipes.Client.Core.Navigation;

// Passing parameters: a ViewModel implements this to receive navigation parameters.
// (Instead of Shell's IQueryAttributable, so the ViewModel stays MAUI-free.)
public interface INavigationParameterReceiver
{
    Task OnNavigatedTo(Dictionary<string, object> parameters);
}
