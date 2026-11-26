using System.Net;

namespace RapidRedPanda.ISBM.NotifyListener.Sample.Notification;

public sealed class NotificationListenerOptions
{
    public NotificationListenerOptions(string listenerUrl)
    {
        if (!Uri.TryCreate(listenerUrl, UriKind.Absolute, out Uri? uri))
        {
            throw new ArgumentException(
                "Enter an absolute URL such as http://127.0.0.1:8080.",
                nameof(listenerUrl));
        }

        if (uri.Scheme is not ("http" or "https"))
        {
            throw new ArgumentException(
                "Only HTTP and HTTPS are supported.",
                nameof(listenerUrl));
        }

        if (string.IsNullOrWhiteSpace(uri.Host) ||
            !string.IsNullOrEmpty(uri.UserInfo) ||
            !string.IsNullOrEmpty(uri.Fragment))
        {
            throw new ArgumentException(
                "The URL must have a host and cannot contain credentials or a fragment.",
                nameof(listenerUrl));
        }

        if (uri.Port == 0)
        {
            throw new ArgumentException("Specify a fixed listener port instead of port zero.", nameof(listenerUrl));
        }

        UriBuilder originBuilder = new(uri.Scheme, uri.Host, uri.Port);

        Origin = originBuilder.Uri.GetLeftPart(UriPartial.Authority);
        PathBase = uri.AbsolutePath == "/" ? string.Empty : uri.AbsolutePath.TrimEnd('/');
        AdvertisedUrl = $"{Origin}{PathBase}{uri.Query}";
        IsLoopbackBinding = string.Equals(uri.Host, "localhost", StringComparison.OrdinalIgnoreCase) ||
            (IPAddress.TryParse(uri.DnsSafeHost, out IPAddress? address) && IPAddress.IsLoopback(address));
    }

    public string Origin { get; }

    public string PathBase { get; }

    public string AdvertisedUrl { get; }

    public bool AllowNonLoopbackBinding { get; init; }
    public long MaxNotificationBodyBytes { get; init; } = 65_536;
    public int MaxTrackedNotifications { get; init; } = 10_000;
    public TimeSpan DuplicateRetentionPeriod { get; init; } = TimeSpan.FromMinutes(60);
    public TimeProvider TimeProvider { get; init; } = TimeProvider.System;

    public string RoutePattern { get; init; } = "/notifications/{sessionId}/{messageId}";

    public string NotificationRoute => JoinPath(PathBase, RoutePattern);

    internal bool IsLoopbackBinding { get; }

    internal void Validate()
    {
        if (!IsLoopbackBinding && !AllowNonLoopbackBinding)
        {
            throw new ArgumentException("Non-loopback listener binding requires explicit authorization.", nameof(AllowNonLoopbackBinding));
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(MaxNotificationBodyBytes);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(MaxTrackedNotifications);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(DuplicateRetentionPeriod, TimeSpan.Zero);
        ArgumentNullException.ThrowIfNull(TimeProvider);
    }

    private static string JoinPath(string pathBase, string route)
    {
        string prefix = pathBase.TrimEnd('/');
        return string.IsNullOrEmpty(prefix) ? route : $"{prefix}{route}";
    }
}
