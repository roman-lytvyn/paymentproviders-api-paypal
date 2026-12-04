using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The category, subcategory and MCC code of the business.</summary>
public class BusinessIndustry
{
    /// <summary>The customer's business category code. PayPal uses industry standard seller category codes.</summary>
    [JsonProperty("category")]
    public string? Category { get; set; }

    /// <summary>The customer's business seller category code. PayPal uses industry standard seller category codes.</summary>
    [JsonProperty("mcc_code")]
    public string? MccCode { get; set; }

    /// <summary>The customer's business subcategory code. PayPal uses industry standard seller subcategory codes.</summary>
    [JsonProperty("subcategory")]
    public string? Subcategory { get; set; }
}
