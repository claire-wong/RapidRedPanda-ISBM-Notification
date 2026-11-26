# Send Your First Notification

Run the listener locally and send two synthetic callbacks. This exercise uses PowerShell 7 and needs no ISBM Host, database, broker, or credentials.

## 1. Check the SDK

Open a terminal in the repository folder. Use the current serviced .NET 10 SDK. To run an already built application, the ASP.NET Core 10 Runtime is required. [Download .NET 10](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)

```powershell
dotnet --version
dotnet --list-runtimes
```

Look for a 10.0 SDK and entries for both `Microsoft.NETCore.App` and `Microsoft.AspNetCore.App` on the 10.0 runtime line. The source builds without external NuGet packages. These instructions were validated on Windows.

## 2. Build and Run the Listener

```powershell
dotnet build RapidRedPanda.ISBM.NotifyListener.Sample.slnx -c Release
dotnet run --project RapidRedPanda.ISBM.NotifyListener.Sample.csproj -c Release --no-build --no-launch-profile
```

At the listener prompt, press Enter to use `http://127.0.0.1:8080`. Leave this terminal open. It should display the route template `http://127.0.0.1:8080/notifications/{sessionId}/{messageId}`.

## 3. Send a Message Notification

Open a second PowerShell window. Replace the port in both examples if you entered a different one.

```powershell
$listener = 'http://127.0.0.1:8080'
$notice = @{
    Uri = "$listener/notifications/subscription-demo/publication-demo"
    Method = 'Put'
    ContentType = 'application/json'
    Body = @{ topics = @('Synthetic.Temperature') } | ConvertTo-Json -Compress
    TimeoutSec = 10
}
(Invoke-WebRequest @notice).StatusCode
```

You should see `204` in PowerShell. The listener prints `MESSAGE AVAILABLE`, the two IDs, and `Synthetic.Temperature`. Sending the same request again raises another event and marks the ID pair as a duplicate while it remains tracked.

## 4. Send a Response Notification

In the same PowerShell window, run:

```powershell
$notice = @{
    Uri = "$listener/notifications/consumer-demo/response-demo"
    Method = 'Put'
    ContentType = 'application/json'
    Body = @{ requestMessageId = 'request-demo' } | ConvertTo-Json -Compress
    TimeoutSec = 10
}
(Invoke-WebRequest @notice).StatusCode
```

Expect `204` and `RESPONSE AVAILABLE`. The display shows `response-demo` as the available message ID and `request-demo` as the original request ID. Both examples send only callback metadata.

## 5. Stop the Listener

Press Ctrl+C in the listener terminal. Restart the program if you want to use a different port or path prefix.

Continue with [Connect to a Development Host](host-integration.md) or [Configuration and Troubleshooting](../operations/troubleshooting.md).
