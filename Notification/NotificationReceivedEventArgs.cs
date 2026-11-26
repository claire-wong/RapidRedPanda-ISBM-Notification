namespace RapidRedPanda.ISBM.NotifyListener.Sample.Notification;

public sealed class NotificationReceivedEventArgs : EventArgs
{
    public NotificationReceivedEventArgs(
        NotificationMessage notification,
        DateTimeOffset receivedUtc,
        string? remoteAddress,
        bool isDuplicate)
    {
        Notification = notification;
        ReceivedUtc = receivedUtc;
        RemoteAddress = remoteAddress;
        IsDuplicate = isDuplicate;
    }

    public NotificationMessage Notification { get; }

    public DateTimeOffset ReceivedUtc { get; }

    public string? RemoteAddress { get; }

    public bool IsDuplicate { get; }
}
