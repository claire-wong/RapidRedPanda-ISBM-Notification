using System.Globalization;
using System.Text;
using RapidRedPanda.ISBM.NotifyListener.Sample.Notification;

namespace RapidRedPanda.ISBM.NotifyListener.Sample.Demo;

public sealed class ConsoleNotificationDisplay
{
    private readonly object _gate = new();

    public void Display(object? sender, NotificationReceivedEventArgs args)
    {
        lock (_gate)
        {
            DisplayCore(args);
        }
    }

    private static void DisplayCore(NotificationReceivedEventArgs args)
    {
        NotificationMessage notification = args.Notification;
        string heading = notification.IsResponseNotification
            ? "RESPONSE AVAILABLE"
            : "MESSAGE AVAILABLE";

        Console.ForegroundColor = args.IsDuplicate
            ? ConsoleColor.Yellow
            : ConsoleColor.Green;
        Console.WriteLine($"[{args.ReceivedUtc.ToLocalTime():HH:mm:ss.fff}] {heading}");
        Console.ResetColor();

        if (notification.IsResponseNotification)
        {
            Console.WriteLine($"  Session ID         : {EscapeForDisplay(notification.SessionId)}");
            Console.WriteLine($"  Message ID         : {EscapeForDisplay(notification.MessageId)}");
            Console.WriteLine($"  Request Message ID : {EscapeForDisplay(notification.RequestMessageId ?? string.Empty)}");
            Console.WriteLine($"  Source             : {EscapeForDisplay(args.RemoteAddress ?? "unknown")}");
            Console.WriteLine();
            return;
        }

        Console.WriteLine($"  Session ID : {EscapeForDisplay(notification.SessionId)}");
        Console.WriteLine($"  Message ID : {EscapeForDisplay(notification.MessageId)}");
        Console.WriteLine($"  Source     : {EscapeForDisplay(args.RemoteAddress ?? "unknown")}");
        Console.WriteLine("  Topics     :");

        if (notification.Topics.Count == 0)
        {
            Console.WriteLine("    (none)");
        }
        else
        {
            foreach (string topic in notification.Topics)
            {
                Console.WriteLine($"    - {EscapeForDisplay(topic)}");
            }
        }

        Console.WriteLine();
    }
    private static string EscapeForDisplay(string value)
    {
        StringBuilder escaped = new(value.Length);
        Span<char> buffer = stackalloc char[2];
        foreach (Rune rune in value.EnumerateRunes())
        {
            if (Rune.GetUnicodeCategory(rune) is UnicodeCategory.Control or UnicodeCategory.Format
                or UnicodeCategory.LineSeparator or UnicodeCategory.ParagraphSeparator)
            {
                escaped.Append(rune.IsBmp ? "\\u" : "\\U");
                escaped.Append(rune.Value.ToString(rune.IsBmp ? "X4" : "X8", CultureInfo.InvariantCulture));
            }
            else
            {
                escaped.Append(buffer[..rune.EncodeToUtf16(buffer)]);
            }
        }

        return escaped.ToString();
    }
}
