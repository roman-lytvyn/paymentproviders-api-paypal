using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The bank account ID. An ID with <c>ROUTING_NUMBER_1</c> is required.</summary>
public class Identifier
{
    /// <summary>The bank account ID type.</summary>
    /// <seealso cref="IdentifierType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The value of account identifier.</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }
}
