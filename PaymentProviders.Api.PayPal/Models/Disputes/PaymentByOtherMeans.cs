using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payment by other means details.</summary>
public class PaymentByOtherMeans
{
    /// <summary>If <c>true</c>, indicates that a charge was made that is different from the original charge.</summary>
    [JsonProperty("charge_different_from_original")]
    public bool? ChargeDifferentFromOriginal { get; set; }

    /// <summary>If <c>true</c>, indicates that a duplicate transaction was received.</summary>
    [JsonProperty("received_duplicate")]
    public bool? ReceivedDuplicate { get; set; }

    /// <summary>The payment method.</summary>
    /// <seealso cref="PaymentByOtherMeansPaymentMethod"/>
    [JsonProperty("payment_method")]
    public string? PaymentMethod { get; set; }

    /// <summary>Last 2-4 characters of the payment instrument. For payment_method CHECK, payment_instrument_suffix entered must be of minimum length 2-4 characters. For payment_method CREDIT_CARD, DEBIT_CARD, GIFT_CARD, BANK_TRANSFER, payment_instrument_suffix entered must be of length 4.</summary>
    [JsonProperty("payment_instrument_suffix")]
    public string? PaymentInstrumentSuffix { get; set; }
}
