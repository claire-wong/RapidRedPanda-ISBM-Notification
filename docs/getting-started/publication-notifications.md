# Publication Notifications

A provider posts a publication to the Host. Each eligible subscription can receive an availability callback. The consumer reads and removes the publication through its own subscription session.

![Publication workflow from subscription and publication through the Host’s callback and the consumer’s separate read](../../Images/ISBM%20Publication%20Notification%20Workflow.png)

The 204 in the diagram acknowledges the callback. The separate publication read returns the application payload when it is available. `NotificationReceived` is an event inside the process that hosts the listener. The standalone sample uses it to print a notice.

## 1. Start the Listener and Open Sessions

Prepare the [development Host and PowerShell client](host-integration.md) with a `Publication` channel. In a listener terminal, [start the sample](README.md) and enter `http://127.0.0.1:8080/subscriber`. In the prepared PowerShell client window, run:

```powershell
$channel = [uri]::EscapeDataString((Read-Host 'Publication channel URI').Trim())
$topic = 'Synthetic.Temperature'
$subscription = Invoke-Isbm -Method Post -Path "channels/$channel/subscription-sessions" -Body @{
    topics = @($topic)
    listenerUrl = 'http://127.0.0.1:8080/subscriber'
}
$publisher = Invoke-Isbm -Method Post -Path "channels/$channel/publication-sessions"
```

Open the subscription before publishing. Use the same topic in the subscription and the publication.

## 2. Publish and Observe the Callback

```powershell
$posted = Invoke-Isbm -Method Post -Path "sessions/$($publisher.sessionId)/publications" -Body @{
    topics = @($topic)
    messageContent = @{ content = @{ sensor = 'demo-01'; value = 21 } }
}
$posted.messageId
```

Wait for `MESSAGE AVAILABLE`. The listener session ID should match `$subscription.sessionId` and its message ID should match `$posted.messageId` in an otherwise empty demo subscription. The topics come from the callback. For an end-to-end check, verify the Host recorded a successful 204 callback separately from the event displayed by the listener.

## 3. Read and Clean Up

```powershell
$publication = Invoke-Isbm -Method Get -Path "sessions/$($subscription.sessionId)/publication"
$publication.messageId
$publication.messageContent.content
```

Compare the message ID to the callback and check for the synthetic sensor and value. Once processed, remove the delivered publication from this subscription and close both sessions.

```powershell
Invoke-Isbm -Method Delete -Path "sessions/$($subscription.sessionId)/publication"
Invoke-Isbm -Method Delete -Path "sessions/$($subscription.sessionId)"
Invoke-Isbm -Method Delete -Path "sessions/$($publisher.sessionId)"
```

Stop the listener. A consumer that omits `listenerUrl` can still read by polling its subscription.

[REST Callback Reference](../api/notifications.md)
