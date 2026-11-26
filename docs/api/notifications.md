# REST Callback Reference

The Host calls the listener with `PUT /notifications/{sessionId}/{messageId}` and `Content-Type: application/json`. A prefix in the listener URL appears before `/notifications/`. The callback is an availability notice. The receiving application uses an ISBM read operation for the message payload.

## Request Fields

| Field | Location | Meaning |
| --- | --- | --- |
| `sessionId` | Path | Recipient session ID. |
| `messageId` | Path | Available publication, request, or response ID. |
| `topics` | JSON object, optional | Topic strings for publication or request notices. |
| `requestMessageId` | JSON object, optional | Original request ID for a consumer response notice. |

Both path IDs are opaque strings. The sample preserves the route-bound text, including letter case. Values must fit in their respective URL path segments and are subject to ASP.NET Core routing and URL encoding. RapidRedPanda ISBM Host source uses GUID-shaped route IDs.

Send `{"topics":["Synthetic.Temperature"]}` for a publication or request notice. Send `{"requestMessageId":"request-demo"}` for a response notice. An empty JSON object `{}` is valid. The sample treats a nonblank correlation ID as a response and hides topics in that console view. The receiving application uses its session context to interpret a message notice. [OpenO&M ISBM 2.0 specification, section 5.3](https://www.openoandm.org/files/standards/ISBM-2.0.pdf#page=31)

## Responses and Duplicates

| HTTP status | Meaning in the listener |
| --- | --- |
| `204 No Content` | Accepted and all synchronous subscribers completed normally. Repeated callbacks also raise an event. |
| `400 Bad Request` | Missing or null JSON body, malformed JSON, or an incompatible JSON type. |
| `404 Not Found` | Path does not match the listener route. |
| `405 Method Not Allowed` | Route matched but the method was not PUT. |
| `413 Content Too Large` | Body exceeds the configured limit, 65,536 bytes by default. |
| `500 Internal Server Error` | A synchronous subscriber threw. Other subscribers were still invoked. |

Invalid bodies do not enter duplicate tracking. A valid callback is recorded before event dispatch, so a retried delivery after HTTP 500 may already be marked duplicate. The key is the case-sensitive pair of session ID and message ID. Defaults retain up to 10,000 pairs for up to 60 minutes from first receipt, with lazy expiry and oldest-first eviction. A pair can be marked as new after expiry, eviction, or restart. Delivery order and exactly-once processing are outside the sample contract.

## Handle the Event in Your Application

Subscribe to `NotificationReceived` before calling `StartAsync`. The event supplies `Notification`, `ReceivedUtc`, `RemoteAddress`, and `IsDuplicate`. Use your own session context to choose the read operation. Keep synchronous handlers short because their completion determines when the callback returns. A listener instance supports one start attempt. Create another instance to restart.

[Configuration and Troubleshooting](../operations/troubleshooting.md)
