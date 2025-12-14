using CommunityToolkit.Mvvm.Messaging.Messages;

namespace Services.Messages;


public class ApplyPasswordMessage(string entry) : ValueChangedMessage<string>(entry);
