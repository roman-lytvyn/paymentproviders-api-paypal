# PayPal API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Fpaypal?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/paypal/-/pipelines)
[![coverage](https://img.shields.io/gitlab/pipeline-coverage/payments%2Fapi%2Fpaypal?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/paypal/-/pipelines)
[![endpoints](https://img.shields.io/endpoint?url=https%3A%2F%2Fgit.lytvyn.org%2Fapi%2Fv4%2Fprojects%2Fpayments%252Fapi%252Fpaypal%2Fjobs%2Fartifacts%2Fmain%2Fraw%2FTestResults%2Fendpoints.json%3Fjob%3Dintegration-tests)](https://git.lytvyn.org/payments/api/paypal/-/jobs/artifacts/main/raw/TestResults/endpoints.txt?job=integration-tests)
[![NuGet version](https://img.shields.io/nuget/v/PaymentProviders.Api.PayPal)](https://www.nuget.org/packages/PaymentProviders.Api.PayPal)
[![NuGet downloads](https://img.shields.io/nuget/dt/PaymentProviders.Api.PayPal)](https://www.nuget.org/packages/PaymentProviders.Api.PayPal)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue)](https://git.lytvyn.org/payments/api/paypal/-/blob/main/LICENSE)

A typed client for the [PayPal REST API](https://developer.paypal.com/api/rest/): orders and payments, saved payment
methods, subscriptions, invoices, disputes, payouts, reports and webhooks.

- **Signs in for you.** Give it the client ID and secret; it gets the access token and renews it.
- **No exceptions for API errors.** Every call returns a response that holds either the result or PayPal's error.
- **Runs almost anywhere.** Targets `netstandard2.0` and `net10.0`.

## Installation

```shell
dotnet add package PaymentProviders.Api.PayPal
```

## Quick start

Create an app on the [PayPal Developer Dashboard](https://developer.paypal.com/dashboard/applications), take its
client ID and secret, then create an order:

```csharp
using PaymentProviders.Api.PayPal;
using PaymentProviders.Api.PayPal.Models;

var paypal = PayPalApiClient.Create(clientId, clientSecret);

var order = await paypal.Orders.CreateAsync(new OrderRequest
{
    Intent = CheckoutPaymentIntent.Capture,
    PurchaseUnits = new List<PurchaseUnitRequest>
    {
        new() { Amount = new AmountWithBreakdown { CurrencyCode = PayPalCurrencies.Eur, Value = "12.50" } }
    }
});

if (order.IsSuccess)
    Console.WriteLine($"Send the buyer to {order.Value!.Links!.First(link => link.Rel == "approve").Href}");
```

The client uses the PayPal sandbox. For real payments ask for the live environment:

```csharp
var paypal = PayPalApiClient.Create(clientId, clientSecret, PayPalEnvironment.Live);
```

## Common tasks

### Take the money after the buyer approves

```csharp
var captured = await paypal.Orders.CaptureAsync(orderId);

if (captured.Value?.Status == OrderStatus.Completed)
    Console.WriteLine("Paid");
```

Known values such as `OrderStatus.Completed` come as constants. The properties stay strings, so a value PayPal adds
later still reaches you.

### Bring the buyer back to your site

Give the return addresses with the order. The link to send the buyer to is then called `payer-action`, and PayPal
asks for a request ID:

```csharp
var order = await paypal.Orders.CreateAsync(new OrderRequest
{
    Intent = CheckoutPaymentIntent.Capture,
    PurchaseUnits = new List<PurchaseUnitRequest>
    {
        new() { Amount = new AmountWithBreakdown { CurrencyCode = PayPalCurrencies.Eur, Value = "12.50" } }
    },
    PaymentSource = new PaymentSource
    {
        Paypal = new PaypalWallet
        {
            ExperienceContext = new PaypalWalletExperienceContext
            {
                ReturnUrl = "https://example.com/thank-you",
                CancelUrl = "https://example.com/cart",
                ShippingPreference = ShippingPreference.NoShipping,
                UserAction = PaypalWalletUserAction.PayNow
            }
        }
    }
}, new PayPalRequestOptions { RequestId = $"order-{orderNumber}" });
```

### Get a token for the browser

```csharp
var token = await paypal.Authentication.GenerateClientTokenAsync();

var clientToken = token.Value?.AccessToken; // initialize PayPal's JavaScript SDK v6 with it
```

### Refund a payment safely

A request ID makes a repeated request return the first refund instead of paying twice:

```csharp
var refund = await paypal.Captures.RefundAsync(
    captureId,
    new RefundRequest { Amount = new Money { CurrencyCode = PayPalCurrencies.Eur, Value = "5.00" } }, // leave Amount out to refund everything
    new PayPalRequestOptions { RequestId = $"refund-{orderNumber}" });
```

### Look at open disputes

```csharp
var disputes = await paypal.Disputes.ListAsync();

foreach (var dispute in disputes.Value?.Items ?? [])
    Console.WriteLine($"{dispute.DisputeId}: {dispute.Reason} {dispute.Status}");
```

### Attach a document to a dispute

```csharp
using var file = File.OpenRead("delivery-proof.pdf");

var result = await paypal.Disputes.ProvideEvidenceAsync(disputeId, files: [new PayPalFile(file, "delivery-proof.pdf")]);
```

## Handling responses

Calls return `PayPalResponse<T>`, or `PayPalResponse` when PayPal sends nothing back.

| Member | Meaning |
|---|---|
| `IsSuccess` | `true` when PayPal accepted the request |
| `StatusCode` | HTTP status code of the answer |
| `Value` | the result, `null` when the call failed |
| `Error` | what PayPal reported, `null` when the call succeeded |
| `DebugId` | id of the request, to quote to PayPal support |

```csharp
var response = await paypal.Orders.GetAsync(orderId);

if (!response.IsSuccess)
    Console.WriteLine($"{response.StatusCode}: {response.Error?.Name} {response.Error?.Message} ({response.DebugId})");
```

## Cancellation and client settings

Every call takes an optional `CancellationToken`:

```csharp
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

var order = await paypal.Orders.GetAsync(orderId, cancellationToken: timeout.Token);
```

The request timeout is a setting. The third argument of the constructor takes your own
`HttpMessageHandler`, for example for a proxy:

```csharp
var paypal = new PayPalApiClient(new PayPalApiSettings
{
    ClientId = clientId,
    ClientSecret = clientSecret,
    Environment = PayPalEnvironment.Live,
    Timeout = TimeSpan.FromSeconds(30)
}, innerHandler: new HttpClientHandler { Proxy = proxy });
```

## Webhooks

Check the signature on the **raw** request body before trusting a notification. Create the verifier once and reuse it:

```csharp
var verifier = new PayPalWebhookVerifier();

app.MapPost("/paypal/events", async (HttpRequest request) =>
{
    using var reader = new StreamReader(request.Body);
    var body = await reader.ReadToEndAsync();

    var headers = PayPalWebhookHeaders.From(name => request.Headers[name]);
    if (!await verifier.VerifyAsync(headers, webhookId, body))
        return Results.BadRequest();

    // handle the notification in body
    return Results.Ok();
});
```

`webhookId` is the ID PayPal shows for your webhook. To let PayPal check the signature instead, call
`paypal.Webhooks.VerifySignatureAsync(headers, webhookId, body)`.

Compare the event type with the constants in `PayPalEventTypes`, for example `PayPalEventTypes.CheckoutOrderApproved`.

## Constants for fixed values

The properties stay strings, so a value PayPal adds later still reaches you. The known values come as constants:

- `PayPalCurrencies` lists the currencies PayPal accepts, `PayPalCountries` the countries it supports and
  `PayPalEventTypes` the webhook events.
- Every other property with a fixed set of values has a class named after what it holds, for example
  `OrderStatus`, `OrderUserAction`, `PlanStatus` or `CardNetwork`. Properties that share the same values share the class.

The documentation of each property links to its class.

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
var paypal = new PayPalApiClient(new PayPalApiSettings { ClientId = clientId, ClientSecret = clientSecret }, new ConsoleApiLogger());
```

> **Careful:** headers and bodies contain your client secret, access tokens and personal data. Do not write them to
> logs as they are.

## Running the tests

The unit tests need no PayPal account:

```
dotnet test PaymentProviders.Api.PayPal.UnitTests
```

The integration tests call the PayPal sandbox. Put the client ID and secret of a sandbox app into the
`PAYPAL_CLIENT_ID` and `PAYPAL_CLIENT_SECRET` environment variables (or on two lines of a `key.txt` file in the
integration test project) and run:

```
dotnet test PaymentProviders.Api.PayPal.IntegrationTests
```

Without them these tests are skipped.

A run also writes `endpoints.txt` next to the test assembly: every endpoint of the client, marked as successful or as
refused by the sandbox with the reason listed in `SandboxLimits.cs`. The pipeline fails on an endpoint with neither.

## License

[MIT](https://git.lytvyn.org/payments/api/paypal/-/blob/main/LICENSE)
