using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The vaulted payment method details.</summary>
public class PaymentTokenPaymentSource
{
    /// <summary>The customer who approves and pays for the order. The customer is also known as the payer.</summary>
    [JsonProperty("paypal")]
    public PayerBase? Paypal { get; set; }

    /// <summary>Payment Token info for Venmo payment source.</summary>
    [JsonProperty("venmo")]
    public VenmoPaymentTokenInfo? Venmo { get; set; }
}
