using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

public class BusinessNameDetail
{
    /// <summary>Required. The business name of the party.</summary>
    [JsonProperty("business_name")]
    public string? BusinessName { get; set; }

    /// <summary>The type of business name. For example, trading name.</summary>
    /// <seealso cref="BusinessNameType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
