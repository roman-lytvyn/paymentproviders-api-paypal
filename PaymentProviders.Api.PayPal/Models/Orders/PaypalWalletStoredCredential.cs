using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Provides additional details to process a payment using the PayPal wallet billing agreement or a vaulted payment method that has been stored or is intended to be stored.</summary>
public class PaypalWalletStoredCredential
{
    /// <summary>The person or party who initiated or triggered the payment.</summary>
    /// <seealso cref="PaymentInitiator"/>
    [JsonProperty("payment_initiator")]
    public string? PaymentInitiator { get; set; }

    /// <summary>DEPRECATED. Expected business/pricing model for the billing agreement, Please use usage_pattern instead. DEPRECATED See usage_pattern</summary>
    /// <seealso cref="ChargePattern"/>
    [JsonProperty("charge_pattern")]
    public string? ChargePattern { get; set; }

    /// <summary>Expected business/pricing model for the billing agreement.</summary>
    /// <seealso cref="ChargePattern"/>
    [JsonProperty("usage_pattern")]
    public string? UsagePattern { get; set; }

    /// <summary>Indicates if this is a <c>first</c> or <c>subsequent</c> payment using a stored payment source (also referred to as stored credential or card on file).</summary>
    /// <seealso cref="StoredPaymentSourceUsageType"/>
    [JsonProperty("usage")]
    public string? Usage { get; set; }
}
