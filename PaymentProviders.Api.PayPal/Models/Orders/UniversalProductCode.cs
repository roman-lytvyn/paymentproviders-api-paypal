using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The Universal Product Code of the item.</summary>
public class UniversalProductCode
{
    /// <summary>The Universal Product Code type.</summary>
    /// <seealso cref="UniversalProductCodeType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The UPC product code of the item.</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }
}
