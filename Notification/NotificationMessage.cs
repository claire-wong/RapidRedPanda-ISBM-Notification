namespace RapidRedPanda.ISBM.NotifyListener.Sample.Notification;

public sealed record NotificationMessage(
    string SessionId,
    string MessageId,
    IReadOnlyList<string> Topics,
    string? RequestMessageId)
{
    public bool IsResponseNotification => !string.IsNullOrWhiteSpace(RequestMessageId);
}
