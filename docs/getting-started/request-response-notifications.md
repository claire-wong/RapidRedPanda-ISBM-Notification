# Request and Response Notifications

A request consumer submits a request. The Host notifies the provider’s listener that a request can be read. When the provider submits a response, the Host notifies the consumer’s listener.

![Request and response workflow showing two receiving sessions, two callbacks, and a response correlated with the original request ID](../../Images/ISBM%20Request-Response%20Notification%20Workflow.png)

## 1. Start Two Listeners and Open Sessions

Prepare the [development Host and PowerShell client](host-integration.md) with a `Request` channel. [Start one listener](README.md) at `http://127.0.0.1:8080/provider` and a second at `http://127.0.0.1:8081/consumer`. Use separate terminals.

```powershell
$channel = [uri]::EscapeDataString((Read-Host 'Request channel URI').Trim())
$topic = 'Synthetic.Status'
$provider = Invoke-Isbm -Method Post -Path "channels/$channel/provider-request-sessions" -Body @{
    topics = @($topic)
    listenerUrl = 'http://127.0.0.1:8080/provider'
}
$consumer = Invoke-Isbm -Method Post -Path "channels/$channel/consumer-request-sessions" -Body @{
    listenerUrl = 'http://127.0.0.1:8081/consumer'
}
```

Wait until both session opens succeed before posting the request.

## 2. Submit and Read the Request

```powershell
$postedRequest = Invoke-Isbm -Method Post -Path "sessions/$($consumer.sessionId)/requests" -Body @{
    topics = @($topic)
    messageContent = @{ content = @{ action = 'ReadStatus' } }
}
$requestId = $postedRequest.messageId
$requestId
```

The provider listener should display `MESSAGE AVAILABLE`. Its session ID is the provider request session ID. Its message ID is the available request ID.

```powershell
$request = Invoke-Isbm -Method Get -Path "sessions/$($provider.sessionId)/request"
$request.messageId
$request.messageContent.content
```

Check that the read returns `$requestId` and the synthetic `ReadStatus` action. Use the received ID to correlate the response.

## 3. Submit and Read the Response

```powershell
$postedResponse = Invoke-Isbm -Method Post -Path "sessions/$($provider.sessionId)/requests/$($request.messageId)/responses" -Body @{
    messageContent = @{ content = @{ status = 'Ready' } }
}
$postedResponse.messageId
```

The consumer listener should display `RESPONSE AVAILABLE`. Compare the three values:

| Callback value | Expect |
| --- | --- |
| Session ID | `$consumer.sessionId` |
| Message ID | `$postedResponse.messageId`, the available response |
| Request Message ID | `$requestId`, the original request |

Use the **original request ID** in the consumer read route. For an end-to-end check, verify the Host recorded a 204 for each callback.

```powershell
$response = Invoke-Isbm -Method Get -Path "sessions/$($consumer.sessionId)/requests/$requestId/response"
$response.messageId
$response.messageContent.content
```

Check the response ID and the synthetic `Ready` status.

## 4. Clean Up

After successful reads and response submission, remove the processed request and response and close both sessions.

```powershell
Invoke-Isbm -Method Delete -Path "sessions/$($provider.sessionId)/request"
Invoke-Isbm -Method Delete -Path "sessions/$($consumer.sessionId)/requests/$requestId/response"
Invoke-Isbm -Method Delete -Path "sessions/$($provider.sessionId)"
Invoke-Isbm -Method Delete -Path "sessions/$($consumer.sessionId)"
```

Stop both listener windows. Close the PowerShell window when finished with the test credentials.

[REST Callback Reference](../api/notifications.md)
