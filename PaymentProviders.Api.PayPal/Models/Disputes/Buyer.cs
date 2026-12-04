using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The details for the customer who funds the payment. For example, the customer's first name, last name, and email address.</summary>
public class Buyer
{
    /// <summary>The customer's name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }
}
