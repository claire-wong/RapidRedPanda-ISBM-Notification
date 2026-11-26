# Connect to a Development Host

Use this setup for the [Publication](publication-notifications.md) and [Request and Response](request-response-notifications.md) workflows. The examples use one PowerShell client window for both roles and separate listener windows. In an application, the roles can run in separate processes.

## 1. Prepare the Host and Test Channel

Use a running RapidRedPanda ISBM Host configured with dedicated development SQL Server and Azure Service Bus resources. Run the Host and listeners on the same machine and in the same network namespace for the loopback examples. Confirm that notification dispatch is enabled.

Ask the development Host administrator for the HTTPS API address, the URI of a synthetic channel of the required type, and its test `UsernameToken` credentials. The workflows assume a channel already exists. Choose a topic shared by the sender and the receiving session.

The project owner confirmed a live Host–listener integration test passed. These scripts follow the inspected Host endpoints. Their individual steps, retry variants, and public ClientAdapter behavior were outside the independent Host validation.

## 2. Prepare a PowerShell Client

Open PowerShell 7 and use the HTTPS address and port configured on your Host. This example assumes the Host certificate is trusted and valid for `localhost`.

```powershell
$isbmApi = 'https://localhost:7443/isbm/2.0'
$isbmCredential = Get-Credential -Message 'Enter the test channel credentials'

function Invoke-Isbm {
    param(
        [string]$Method,
        [string]$Path,
        [hashtable]$Body
    )

    $request = @{
        Uri = "$isbmApi/$Path"
        Method = $Method
        Authentication = 'Basic'
        Credential = $isbmCredential
        TimeoutSec = 15
    }

    if ($PSBoundParameters.ContainsKey('Body')) {
        $request.ContentType = 'application/json'
        $request.Body = $Body | ConvertTo-Json -Depth 10 -Compress
    }

    Invoke-RestMethod @request
}
```

The helper sends channel credentials to the Host API over HTTPS. The Host’s separate callback request does not include those credentials. The examples use HTTP for the same-machine callback. HTTPS callbacks require certificate trust in the Host process.

## 3. Register the Listener Base URL

Use the address reachable by the **Host** as the session’s `listenerUrl`. For example, enter `http://127.0.0.1:8080/subscriber` at the listener prompt and register that same base URL. The Host appends `/notifications/{sessionId}/{messageId}`. Keep the host, port, and optional prefix consistent on both sides.

For a separate machine or container, loopback refers to that environment itself. This sample’s remote binding requires explicit opt-in. See [Configuration and Troubleshooting](../operations/troubleshooting.md) before attempting a different topology.
