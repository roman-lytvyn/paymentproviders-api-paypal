using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The details for the merchant who receives the funds and fulfills the order. For example, merchant ID, and contact email address.</summary>
public class Seller
{
    /// <summary>The email address for the merchant's PayPal account.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>The PayPal account ID for the merchant.</summary>
    [JsonProperty("merchant_id")]
    public string? MerchantId { get; set; }

    /// <summary>The name of the merchant.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }
}
