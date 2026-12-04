using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Request to get list of eligible payment methods.</summary>
public class FindEligibleMethodsRequest
{
    /// <summary>Customer who is making a purchase from the merchant/partner.</summary>
    [JsonProperty("customer")]
    public FindEligibleMethodsRequestCustomer? Customer { get; set; }

    /// <summary>Array of purchase units.</summary>
    [JsonProperty("purchase_units")]
    public List<EligibilityPurchaseUnitRequest>? PurchaseUnits { get; set; }

    /// <summary>Preferences of merchant/partner consuming the API.</summary>
    [JsonProperty("preferences")]
    public FindEligibleMethodsRequestPreferences? Preferences { get; set; }
}
