using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The platform or partner fee, commission, or brokerage fee that is associated with the transaction. Not a separate or isolated transaction leg from the external perspective. The platform fee is limited in scope and is always associated with the original payment for the purchase unit.</summary>
public class PlatformFee
{
    /// <summary>The fee for this transaction.</summary>
    [JsonProperty("amount")]
    public Money? Amount { get; set; }

    /// <summary>The recipient of the fee for this transaction.</summary>
    [JsonProperty("payee")]
    public PayeeBase? Payee { get; set; }
}
