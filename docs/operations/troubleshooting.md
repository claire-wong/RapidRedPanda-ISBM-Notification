# Configuration and Troubleshooting

## Listener Settings

The console prompt accepts an absolute HTTP or HTTPS URL. Use a fixed port and an optional path prefix. The sample starts on `http://127.0.0.1:8080` when you press Enter. The startup display omits query values. Keep credentials out of listener URLs.

| Setting | Default | Where to change it |
| --- | --- | --- |
| Listener URL | `http://127.0.0.1:8080` | Console prompt or `NotificationListenerOptions` constructor. |
| Non-loopback binding | Disabled | Explicit `y` in the console prompt or `AllowNonLoopbackBinding` in code. |
| Maximum callback body | 65,536 bytes | `MaxNotificationBodyBytes` in code. |
| Tracked ID pairs | 10,000 | `MaxTrackedNotifications` in code. |
| Duplicate retention | 60 minutes | `DuplicateRetentionPeriod` in code. |

For HTTPS, supply a suitable Kestrel default certificate and use a trusted certificate that matches the callback address. The listener selects the address through its URL and rejects configuring additional addresses through `Kestrel:Endpoints`. [Kestrel endpoint and certificate configuration](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/servers/kestrel/endpoints?view=aspnetcore-10.0)

Ordinary hostnames can act as wildcard bindings in Kestrel. Keep the beginner workflows on loopback. A non-loopback setup requires a trusted network, explicit opt-in, and access controls appropriate to that environment. Channel credentials authenticate calls to the Host. The sample callback has no built-in sender authentication.

## Common Symptoms

| Symptom | What to check |
| --- | --- |
| .NET or ASP.NET Core runtime missing | Check `dotnet --version` and `dotnet --list-runtimes`. Use a serviced .NET 10 SDK for building and the ASP.NET Core 10 Runtime for a built DLL. |
| Listener fails to bind | Choose an available fixed port. Port zero is rejected. Start a new process after changing the address. |
| Local callback returns 404 | Confirm the route includes any configured prefix and both ID segments. Use PUT for callbacks. |
| Local callback returns 400 | Set `Content-Type: application/json` and supply a JSON object even when it is empty. |
| Callback returns 413 | Check the encoded body size against the listener policy. Send only the callback metadata. |
| Callback returns 500 | Check the listener diagnostics for a failing subscriber. The Host may retry within its configured policy. |
| No callback after sending a message | Verify dispatch is enabled, the receiving session registered the reachable base URL before sending, and topics match. Check Host delivery records. |
| Callback received but read returns no message | Check recipient session type, message removal or expiry, and whether the client used the original request ID for a response read. |
| TLS fails | Verify the certificate chain, hostname or IP, and trust in the process making the request. |
| Repeated console entries | Duplicates are delivered with a flag. A repeat after eviction, expiry, or restart can appear new. |

[Send Your First Notification](../getting-started/README.md) · [REST Callback Reference](../api/notifications.md)
