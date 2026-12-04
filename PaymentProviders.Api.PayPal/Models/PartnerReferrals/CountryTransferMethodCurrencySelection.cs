using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Requested country, transfer method and currency.</summary>
public class CountryTransferMethodCurrencySelection
{
    /// <summary>Country.</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>Requested transfer method and currency for a country.</summary>
    [JsonProperty("transfer_methods")]
    public List<TransferMethod>? TransferMethods { get; set; }
}
