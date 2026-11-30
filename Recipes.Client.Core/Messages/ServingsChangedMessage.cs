using CommunityToolkit.Mvvm.Messaging.Messages;

namespace Recipes.Client.Core.Messages;

// Messaging: "the number of servings changed to X"
public class ServingsChangedMessage : ValueChangedMessage<int>
{
    public ServingsChangedMessage(int value) : base(value) { }
}
