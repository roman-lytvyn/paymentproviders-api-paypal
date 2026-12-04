using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Details about the merchant cobranded card used for order purchase.</summary>
public class CobrandedCard
{
    /// <summary>Array of labels for the cobranded card.</summary>
    [JsonProperty("labels")]
    public List<string>? Labels { get; set; }

    /// <summary>Merchant associated with the purchase.</summary>
    [JsonProperty("payee")]
    public PayeeBase? Payee { get; set; }

    /// <summary>Amount that was charged to the cobranded card.</summary>
    [JsonProperty("amount")]
    public Money? Amount { get; set; }
}
