using CommunityToolkit.Mvvm.Messaging.Messages;

using Models;

namespace Services.Messages;

public abstract class EditEntryMessage(Entry entry) : ValueChangedMessage<Entry>(entry);