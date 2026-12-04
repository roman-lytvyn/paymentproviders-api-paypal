using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Requested transfer method and currency for a country.</summary>
public class TransferMethod
{
    /// <summary>Transfer Method type.</summary>
    /// <seealso cref="TransferMethodTransferMethodType"/>
    [JsonProperty("transfer_method_type")]
    public string? TransferMethodType { get; set; }

    /// <summary>Requested Currencies for a Transfer Method.</summary>
    [JsonProperty("currencies")]
    public List<string>? Currencies { get; set; }
}
