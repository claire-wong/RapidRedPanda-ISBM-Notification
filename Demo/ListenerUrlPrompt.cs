using RapidRedPanda.ISBM.NotifyListener.Sample.Notification;

namespace RapidRedPanda.ISBM.NotifyListener.Sample.Demo;

public static class ListenerUrlPrompt
{
    public static NotificationListenerOptions Prompt(string defaultUrl)
    {
        while (true)
        {
            Console.Write($"Listener URL [{defaultUrl}]: ");
            string? entered = Console.ReadLine();
            string candidate = string.IsNullOrWhiteSpace(entered) ? defaultUrl : entered.Trim();

            try
            {
                Console.WriteLine();
                NotificationListenerOptions options = new(candidate);
                if (options.IsLoopbackBinding)
                {
                    return options;
                }

                Console.WriteLine("Warning: This address may expose the callback on other interfaces. ISBM channel credentials do not authenticate callback requests.");
                Console.Write("Allow this binding on a trusted network? [y/N]: ");
                if (string.Equals(Console.ReadLine()?.Trim(), "y", StringComparison.OrdinalIgnoreCase))
                {
                    return new NotificationListenerOptions(candidate) { AllowNonLoopbackBinding = true };
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Invalid listener URL: {ex.Message}");
            }
        }
    }
}
