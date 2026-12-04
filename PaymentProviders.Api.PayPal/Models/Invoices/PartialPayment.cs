using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The partial payment details. Includes the minimum amount that the invoicer expects from the payer.</summary>
public class PartialPayment
{
    /// <summary>Indicates whether the invoice allows a partial payment. If <c>false</c>, the invoice must be paid in full. If <c>true</c>, the invoice allows partial payments. Note: This feature is not available for users in <c>India</c>, <c>Brazil</c>, or <c>Israel</c>.</summary>
    [JsonProperty("allow_partial_payment")]
    public bool? AllowPartialPayment { get; set; }

    /// <summary>The minimum amount allowed for a partial payment. Valid only when <c>allow_partial_payment</c> is <c>true</c>.</summary>
    [JsonProperty("minimum_amount_due")]
    public Money? MinimumAmountDue { get; set; }
}
