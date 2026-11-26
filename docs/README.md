# Notification Listener Documentation

Start with a synthetic HTTP callback to learn what the listener receives. Then use a development Host to see how a receiving application registers a session and retrieves a message.

1. [Send Your First Notification](getting-started/README.md)
2. [Connect to a Development Host](getting-started/host-integration.md)
3. [Publication Notifications](getting-started/publication-notifications.md)
4. [Request and Response Notifications](getting-started/request-response-notifications.md)
5. [REST Callback Reference](api/notifications.md)
6. [Configuration and Troubleshooting](operations/troubleshooting.md)

## Where the Code Lives

| Path | Purpose |
| --- | --- |
| `Program.cs` | Prompts for a listener URL, starts the listener, and waits for shutdown. |
| `Notification/` | Hosts the REST callback, exposes the notification event, and tracks recent ID pairs. |
| `Demo/` | Handles console input and displays notification metadata. |
| `Images/` | Contains the publication and request-response workflow diagrams. |

[Repository README](../README.md)
