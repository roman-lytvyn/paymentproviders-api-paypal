using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The details for the merchant who receives the funds and fulfills the order. The merchant is also known as the payee.</summary>
public class PayeeBase
{
    /// <summary>The email address of merchant.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>The encrypted PayPal account ID of the merchant.</summary>
    [JsonProperty("merchant_id")]
    public string? MerchantId { get; set; }
}
