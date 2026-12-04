using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The customer who approves and pays for the order. The customer is also known as the payer.</summary>
public class PayerBase
{
    /// <summary>The email address of the payer.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>The PayPal-assigned ID for the payer.</summary>
    [JsonProperty("payer_id")]
    public string? PayerId { get; set; }
}
