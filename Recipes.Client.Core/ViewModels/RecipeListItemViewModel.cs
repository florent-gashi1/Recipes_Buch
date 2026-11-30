using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Recipes.Client.Core.Messages;

namespace Recipes.Client.Core.ViewModels;

// Messaging: IRecipient<T> = "I want to receive FavoriteUpdateMessages"
public class RecipeListItemViewModel : ObservableObject, IRecipient<FavoriteUpdateMessage>
{
    public string Id { get; }
    public string Title { get; }

    private bool _isFavorite;
    public bool IsFavorite
    {
        get => _isFavorite;
        private set => SetProperty(ref _isFavorite, value);
    }

    public RecipeListItemViewModel(string id, string title, bool isFavorite)
    {
        Id = id;
        Title = title;
        IsFavorite = isFavorite;

        // Messaging: subscribe; Receive() is called for every FavoriteUpdateMessage
        WeakReferenceMessenger.Default.Register(this);
    }

    void IRecipient<FavoriteUpdateMessage>.Receive(FavoriteUpdateMessage message)
    {
        if (message.RecipeId == Id)
            IsFavorite = message.IsFavorite;
    }
}
