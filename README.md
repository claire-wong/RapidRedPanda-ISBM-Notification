# RapidRedPanda ISBM Notification Listener

RapidRedPanda ISBM Notification is an educational .NET 10 console sample that receives ISBM 2.0 REST availability notifications and displays them as they arrive. You can try it with synthetic callbacks on your own machine or connect it to a development ISBM Host. [Official GitHub repository](https://github.com/claire-wong/RapidRedPanda-ISBM-Notification)

## What Does an ISBM Notification Tell Me?

A notification tells a client that a publication, request, or response is available. The listener receives the message ID and the recipient session ID. The client then uses its session to read the actual message from the Host.

A **channel** groups related messages. A **session** identifies an application’s role on that channel. The receiving application supplies a **listener URL** when it opens a session that should receive notifications. The Host then sends HTTP callbacks to that address.

## Getting Started

Use the current [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) and PowerShell 7 for the examples. From the folder containing the project file, run:

```powershell
dotnet run --project RapidRedPanda.ISBM.NotifyListener.Sample.csproj --no-launch-profile
```

Press Enter to listen on `http://127.0.0.1:8080`. Follow [Send Your First Notification](docs/getting-started/README.md) to send two sample callbacks from another terminal and check for HTTP 204. The standalone exercise needs only the listener and an HTTP client.

## Notification Workflows

### Publication

The consumer registers a listener when it subscribes. After the provider publishes, the Host notifies the listener. The consumer then reads the publication using its subscription session.

![Publication notification workflow showing a provider publishing, the Host notifying the consumer’s listener, and the consumer reading the publication](Images/ISBM%20Publication%20Notification%20Workflow.png)

[Follow the Publication Workflow](docs/getting-started/publication-notifications.md).

### Request and Response

The Host notifies the provider when a request is available and the consumer when a response is available. The response callback carries the response ID in the URL and the original request ID in `requestMessageId`.

![Request and response notification workflow showing the provider receiving a request notice and the consumer receiving a response notice correlated to the original request](Images/ISBM%20Request-Response%20Notification%20Workflow.png)

[Follow the Request and Response Workflow](docs/getting-started/request-response-notifications.md).

## Documentation

| Guide | Start here when you want to… |
| --- | --- |
| [Send Your First Notification](docs/getting-started/README.md) | Build, run, and test the listener on loopback. |
| [Connect to a Development Host](docs/getting-started/host-integration.md) | Set up client credentials, register the listener base URL, and prepare the workflow examples. |
| [REST Callback Reference](docs/api/notifications.md) | Look up the request body, response codes, duplicate handling, and event model. |
| [Configuration and Troubleshooting](docs/operations/troubleshooting.md) | Diagnose binding, connectivity, TLS, and callback failures. |
| [Documentation Index](docs/README.md) | Find all guides in reading order. |

## Validation and Scope

The project owner confirmed that a live runtime integration test with RapidRedPanda ISBM Host passed. Independent validation covers the Windows listener and synthetic loopback callbacks. A scenario-by-scenario record for the owner’s run was unavailable for independent verification. The sample implements the REST notification callback. Keep it on loopback for the tutorials. The callback endpoint has no sender authentication.

[OpenO&M ISBM 2.0 specification, section 5.3](https://www.openoandm.org/files/standards/ISBM-2.0.pdf#page=31)

## Related Projects

- **RapidRedPanda ISBM Host** provides the REST messaging services and sends availability callbacks to registered listeners. [Host repository](https://github.com/claire-wong/RapidRedPanda-ISBM-Host)
- **ISBM Publication Consumer** demonstrates opening a subscription and reading publications. [Consumer repository](https://github.com/claire-wong/ISBM-Publication-Consumer)
- **ISBM Publication Provider** demonstrates posting publications to an ISBM service provider. [Provider repository](https://github.com/claire-wong/ISBM-Publication-Provider)
- **ISBM ClientAdapter SDK Samples** show how .NET clients use the companion ClientAdapter package to call ISBM services. The listener runs independently of that package. [SDK samples repository](https://github.com/claire-wong/RapidRedPanda.ISBM.ClientAdapter.SDK.Samples)

## License

The sample source and original documentation text are licensed under the [MIT License](LICENSE). The workflow diagrams accompany the documentation. Referenced specifications and other third-party materials remain subject to their own terms.
