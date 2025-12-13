using CommunityToolkit.Mvvm.Messaging.Messages;
using Models;

namespace Services.Messages;


public class SurveyEntryMessage(Entry entry) : ValueChangedMessage<Entry>(entry);