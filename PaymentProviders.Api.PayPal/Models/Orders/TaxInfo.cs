using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The tax ID of the customer. The customer is also known as the payer. Both <c>tax_id</c> and <c>tax_id_type</c> are required.</summary>
public class TaxInfo
{
    /// <summary>The customer's tax ID value.</summary>
    [JsonProperty("tax_id")]
    public string? TaxId { get; set; }

    /// <summary>The customer's tax ID type.</summary>
    /// <seealso cref="TaxInfoTaxIdType"/>
    [JsonProperty("tax_id_type")]
    public string? TaxIdType { get; set; }
}
