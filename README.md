# Amazon Pay API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Famazonpay?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/amazonpay/-/pipelines)
[![coverage](https://img.shields.io/gitlab/pipeline-coverage/payments%2Fapi%2Famazonpay?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/amazonpay/-/pipelines)
[![endpoints](https://img.shields.io/endpoint?url=https%3A%2F%2Fgit.lytvyn.org%2Fapi%2Fv4%2Fprojects%2Fpayments%252Fapi%252Famazonpay%2Fjobs%2Fartifacts%2Fmain%2Fraw%2FTestResults%2Fendpoints.json%3Fjob%3Dintegration-tests)](https://git.lytvyn.org/payments/api/amazonpay/-/jobs/artifacts/main/raw/TestResults/endpoints.txt?job=integration-tests)
[![NuGet version](https://img.shields.io/nuget/v/PaymentProviders.Api.AmazonPay)](https://www.nuget.org/packages/PaymentProviders.Api.AmazonPay)
[![NuGet downloads](https://img.shields.io/nuget/dt/PaymentProviders.Api.AmazonPay)](https://www.nuget.org/packages/PaymentProviders.Api.AmazonPay)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue)](https://git.lytvyn.org/payments/api/amazonpay/-/blob/main/LICENSE)

A typed client for the [Amazon Pay API v2](https://developer.amazon.com/docs/amazon-pay-api-v2/introduction.html):
Checkout Sessions, Charge Permissions, Charges, Refunds, Buyers, Reports, Disputes, Merchant Accounts, Delivery Trackers
and the other endpoints of the API.

- **Requests signed.** The client signs every call with your private key and adds the headers Amazon Pay asks for.
- **No exceptions for API errors.** Every call returns a response that holds either the result or Amazon Pay's error.
- **Runs almost anywhere.** Targets `netstandard2.0` and `net10.0`.

## Installation

```shell
dotnet add package PaymentProviders.Api.AmazonPay
```

## Quick start

1. In Seller Central ([Europe](https://sellercentral-europe.amazon.com/), or the site of your region), open Integration >
   Integration Central and create the key pair. Amazon shows the public key ID once the key is created; keep the private
   key file. See [Get set up for integration](https://developer.amazon.com/docs/amazon-pay-checkout/get-set-up-for-integration.html).
2. `storeId` is the Store ID shown on the same page. `AmazonPayRegions` is the region of the account.
3. Create a checkout session:

```csharp
using PaymentProviders.Api.AmazonPay;
using PaymentProviders.Api.AmazonPay.Models;

var amazonPay = AmazonPayApiClient.Create(publicKeyId, privateKey, AmazonPayRegions.Europe);

var created = await amazonPay.CheckoutSessions.CreateAsync(new CreateCheckoutSessionRequest
{
    WebCheckoutDetails = new WebCheckoutDetails
    {
        CheckoutReviewReturnUrl = "https://example.com/checkout/review"
    },
    StoreId = storeId
});

if (created.IsSuccess)
    Console.WriteLine(created.Value!.CheckoutSessionId);
```

`privateKey` is the PEM text of the key, with or without the RSA header. Use `AmazonPayApiClient.CreateSandbox` to work
against the sandbox. Create the client once and share it.

## Common tasks

### Sign the Amazon Pay button

The button takes the payload as JSON and a signature of it. The client signs the payload with your private key:

```csharp
var request = new CreateCheckoutSessionRequest
{
    WebCheckoutDetails = new WebCheckoutDetails
    {
        CheckoutReviewReturnUrl = "https://example.com/checkout/review"
    },
    StoreId = storeId
};

var signature = amazonPay.GenerateButtonSignature(request);
```

Pass the same JSON to the button as `createCheckoutSessionConfig.payloadJSON` and the result as `signature`.

### Complete a checkout

When the buyer is back from Amazon Pay, finalize or complete the session with the amount to charge:

```csharp
var completed = await amazonPay.CheckoutSessions.CompleteAsync("checkout-session-id", new CompleteCheckoutSessionRequest
{
    ChargeAmount = new Price { Amount = 20, CurrencyCode = "EUR" }
});

if (completed.IsSuccess)
    Console.WriteLine(completed.Value!.StatusDetails!.State);
```

### Charge a Charge Permission

```csharp
var charge = await amazonPay.Charges.CreateAsync(new CreateChargeRequest
{
    ChargePermissionId = "S01-1234567-1234567",
    ChargeAmount = new Price { Amount = 20, CurrencyCode = "EUR" },
    CaptureNow = true
});
```

### Capture a charge

```csharp
var captured = await amazonPay.Charges.CaptureAsync("S01-1234567-1234567-C012345", new CaptureChargeRequest
{
    CaptureAmount = new Price { Amount = 20, CurrencyCode = "EUR" }
});
```

### Refund a charge

```csharp
var refund = await amazonPay.Refunds.CreateAsync(new CreateRefundRequest
{
    ChargeId = "S01-1234567-1234567-C012345",
    RefundAmount = new Price { Amount = 5, CurrencyCode = "EUR" }
});
```

### Close a Charge Permission

```csharp
var closed = await amazonPay.ChargePermissions.CloseAsync("S01-1234567-1234567", new CloseChargePermissionRequest
{
    ClosureReason = "Subscription ended",
    CancelPendingCharges = true
});
```

### Request a report

```csharp
var report = await amazonPay.Reports.CreateAsync(new CreateReportRequest
{
    ReportType = "_GET_FLAT_FILE_OFFAMAZONPAYMENTS_AUTHORIZATION_DATA_",
    StartTime = "20250101T000000Z",
    EndTime = "20250131T235959Z"
});
```

## Handling responses

Calls return `AmazonPayResponse<T>`; calls that answer without a body return `AmazonPayResponse`.

| Member | Meaning |
|---|---|
| `IsSuccess` | `true` when Amazon Pay accepted the request |
| `StatusCode` | HTTP status code of the answer |
| `Value` | the answer, `null` when the call failed |
| `Error` | what Amazon Pay reported (`ReasonCode` and `Message`), `null` when the call succeeded |
| `RequestId` | the `x-amz-pay-request-id` of the answer, which Amazon Pay support asks for |

```csharp
var response = await amazonPay.Charges.GetAsync("S01-1234567-1234567-C012345");

if (!response.IsSuccess)
    Console.WriteLine($"{response.StatusCode}: {response.Error} ({response.RequestId})");
```

A call that is answered with something other than an error document, or whose body cannot be read, is reported the same
way: `Error.Text` holds the text of the answer.

## Repeating a call safely

Every POST call carries an idempotency key. The client generates one for each call; to repeat a call without doing it
twice, pass the same key:

```csharp
var options = new AmazonPayRequestOptions { IdempotencyKey = "order-0001-charge" };

var charge = await amazonPay.Charges.CreateAsync(new CreateChargeRequest
{
    ChargePermissionId = "S01-1234567-1234567",
    ChargeAmount = new Price { Amount = 20, CurrencyCode = "EUR" }
}, options);
```

## Cancellation and client settings

Every call takes an optional `CancellationToken`:

```csharp
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

var found = await amazonPay.Charges.GetAsync("S01-1234567-1234567-C012345", cancellationToken: timeout.Token);
```

The settings hold the public key ID, the private key, the region, the environment, the signing algorithm and the request
timeout. A public key ID that starts with `LIVE` or `SANDBOX` selects the environment itself; for any other key ID the
`Environment` setting applies, live when not set. A single call can carry the buyer's authorization token. The second
argument of the constructor takes a logger and the third takes your own `HttpMessageHandler`, for example for a proxy:

```csharp
var client = new AmazonPayApiClient(new AmazonPayApiSettings
{
    PublicKeyId = publicKeyId,
    PrivateKey = privateKey,
    Region = AmazonPayRegions.NorthAmerica,
    Environment = AmazonPayEnvironments.Sandbox,
    Timeout = TimeSpan.FromSeconds(30)
}, innerHandler: new HttpClientHandler { Proxy = proxy });

var buyer = await client.Buyers.GetAsync("buyer-token", new AmazonPayRequestOptions { AuthToken = authToken });
```

## Webhooks

Amazon Pay posts an Instant Payment Notification to the endpoint configured for the merchant account. A notification
only names the object that changed, so read the object back with the API before you act on it. Amazon Pay may send a
notification more than once: skip a `NotificationId` that you already handled. The client does not check the signature of
the envelope. `AmazonPayNotification` reads the envelope and the JSON text inside its `Message`; it is `null` when the
envelope carries no message. Object types and notification types are the constants of
`AmazonPayNotificationObjectTypes` and `AmazonPayNotificationTypes`; the states of a checkout session, charge permission,
charge and refund are the constants of `CheckoutSessionStates`, `ChargePermissionStates`, `ChargeStates` and `RefundStates`.

```csharp
using Newtonsoft.Json;
using PaymentProviders.Api.AmazonPay.Webhooks;

app.MapPost("/amazonpay/events", async (HttpRequest request) =>
{
    using var reader = new StreamReader(request.Body);
    var notification = JsonConvert.DeserializeObject<AmazonPayNotification>(await reader.ReadToEndAsync());

    if (notification?.ObjectId == null)
        return Results.BadRequest();

    if (notification.ObjectType == AmazonPayNotificationObjectTypes.Charge)
    {
        var charge = await amazonPay.Charges.GetAsync(notification.ObjectId);

        // act on charge.Value!.StatusDetails!.State
    }

    return Results.Ok();
});
```

## Logging

Implement [`IApiLogger`](https://git.lytvyn.org/payments/api/core/-/blob/main/PaymentProviders.Api.Core/IApiLogger.cs)
to see every request and response:

```csharp
using PaymentProviders.Api.Core;

public class ConsoleApiLogger : IApiLogger
{
    public Task LogAsync(ApiLogItem item)
    {
        Console.WriteLine($"{item.Request?.Method} {item.Request?.Uri} -> {(int?)item.Response?.StatusCode} in {item.Duration.TotalMilliseconds:F0} ms");
        return Task.CompletedTask;
    }
}
```

```csharp
var amazonPay = new AmazonPayApiClient(settings, new ConsoleApiLogger());
```

> **Careful:** headers and bodies contain your request signatures and your customers' data. Do not write them to logs as they are.

## Running the tests

The unit tests need no Amazon Pay account:

```
dotnet test PaymentProviders.Api.AmazonPay.UnitTests
```

The integration tests call the real Amazon Pay sandbox. Provide the sandbox public key ID, private key and store ID
through the `AMAZONPAY_PUBLIC_KEY_ID`, `AMAZONPAY_PRIVATE_KEY` (or `AMAZONPAY_PRIVATE_KEY_BASE64`), `AMAZONPAY_STORE_ID`
and `AMAZONPAY_REGION` environment variables (or a `key.json` file in the integration test project) and run:

```
dotnet test PaymentProviders.Api.AmazonPay.IntegrationTests
```

Without a sandbox key these tests are skipped. Calls that need a buyer who signed in, a Charge Permission or a partner
account run when `AMAZONPAY_CHARGE_PERMISSION_ID` names an existing Charge Permission. Notification tests additionally need
`AMAZONPAY_IPN_CHANNEL`, `WEBHOOK_INBOX_URL` and `WEBHOOK_INBOX_TOKEN`: the notification address is set in Seller Central
and must point to the inbox channel.

A run also writes `endpoints.txt` next to the test assembly: every endpoint of the client, marked as successful, as
refused by Amazon Pay with the reason listed in `SandboxLimits.cs`, or as pending. The pipeline fails on an endpoint with
neither a successful call nor a reason.

## Test coverage

The client is covered by unit tests only. Its endpoints were not exercised against a live sandbox, and receiving real
webhooks was not verified, because the Amazon Pay test account could not get a Store ID; the request was rejected as "unable to process your request". Request and response models follow the provider's published API
specification, so expect to find differences when you run it against a real account, and please report them.

## License

[MIT](LICENSE)
