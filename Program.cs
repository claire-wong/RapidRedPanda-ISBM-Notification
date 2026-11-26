using RapidRedPanda.ISBM.NotifyListener.Sample.Demo;
using RapidRedPanda.ISBM.NotifyListener.Sample.Notification;

const string defaultListenerUrl = "http://127.0.0.1:8080";

Console.WriteLine("RapidRedPanda ISBM NotifyListener Sample");
Console.WriteLine();

NotificationListenerOptions options = ListenerUrlPrompt.Prompt(defaultListenerUrl);
await using NotificationListener listener = new(options);

ConsoleNotificationDisplay display = new();
listener.NotificationReceived += display.Display;

await listener.StartAsync();

Console.WriteLine($"Listening at {options.Origin}{options.PathBase}");
Console.WriteLine($"Callback route: {listener.CallbackRoute}");
Console.WriteLine("Waiting for ISBM notifications. Press Ctrl+C to stop.");
Console.WriteLine();

await listener.WaitForShutdownAsync();
