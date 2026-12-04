using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Payout specific attributes.</summary>
public class PayoutAttributes
{
    /// <summary>If <c>true</c>, specifies that the merchant or platform is offering goods or services on behalf of 3rd party sellers.</summary>
    [JsonProperty("marketplace")]
    public bool? Marketplace { get; set; }

    /// <summary>If <c>true</c>, specifies that the Kyc is required for the merchant.</summary>
    [JsonProperty("kyc_required")]
    public bool? KycRequired { get; set; }

    /// <summary>Requested country, transfer method and currency.</summary>
    [JsonProperty("country_transfer_method_currency_selection")]
    public List<CountryTransferMethodCurrencySelection>? CountryTransferMethodCurrencySelection { get; set; }
}
