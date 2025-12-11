using CommunityToolkit.Mvvm.Messaging.Messages;

using Interfaces;

namespace Services.Messages;

public class ApplyFilterMessage(EntryFilter filter) : ValueChangedMessage<EntryFilter>(filter);