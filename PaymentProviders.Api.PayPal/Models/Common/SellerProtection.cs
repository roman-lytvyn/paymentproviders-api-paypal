using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The level of protection offered as defined by PayPal Seller Protection for Merchants.</summary>
public class SellerProtection
{
    /// <summary>Indicates whether the transaction is eligible for seller protection. For information, see PayPal Seller Protection for Merchants.</summary>
    /// <seealso cref="SellerProtectionStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>An array of conditions that are covered for the transaction.</summary>
    /// <seealso cref="SellerProtectionDisputeCategories"/>
    [JsonProperty("dispute_categories")]
    public List<string>? DisputeCategories { get; set; }
}
