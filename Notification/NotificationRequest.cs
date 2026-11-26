namespace RapidRedPanda.ISBM.NotifyListener.Sample.Notification;

public sealed record NotificationRequest(
    IReadOnlyList<string>? Topics,
    string? RequestMessageId)
{
    public NotificationMessage ToNotificationMessage(string sessionId, string messageId)
    {
        IReadOnlyList<string> topics = Topics?
            .Where(topic => !string.IsNullOrWhiteSpace(topic))
            .Select(topic => topic.Trim())
            .ToArray() ?? [];

        string? requestMessageId = string.IsNullOrWhiteSpace(RequestMessageId)
            ? null
            : RequestMessageId.Trim();

        return new NotificationMessage(
            sessionId,
            messageId,
            topics,
            requestMessageId);
    }
}
