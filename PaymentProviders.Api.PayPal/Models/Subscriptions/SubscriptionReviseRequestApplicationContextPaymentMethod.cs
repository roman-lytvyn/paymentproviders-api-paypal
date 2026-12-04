using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The customer and merchant payment preferences.</summary>
public class SubscriptionReviseRequestApplicationContextPaymentMethod
{
    /// <summary>The merchant-preferred payment methods.</summary>
    /// <seealso cref="PayeePaymentMethodPreference"/>
    [JsonProperty("payee_preferred")]
    public string? PayeePreferred { get; set; }
}
