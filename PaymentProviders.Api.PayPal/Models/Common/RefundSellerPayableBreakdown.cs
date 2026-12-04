using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The breakdown of the refund.</summary>
public class RefundSellerPayableBreakdown
{
    /// <summary>The amount that the payee refunded to the payer.</summary>
    [JsonProperty("gross_amount")]
    public Money? GrossAmount { get; set; }

    /// <summary>The PayPal fee that was refunded to the payer in the currency of the transaction. This fee might not match the PayPal fee that the payee paid when the payment was captured.</summary>
    [JsonProperty("paypal_fee")]
    public Money? PaypalFee { get; set; }

    /// <summary>The PayPal fee that was refunded to the payer in the receivable currency. Returned only in cases when the receivable currency is different from transaction currency. Example 'CNY'.</summary>
    [JsonProperty("paypal_fee_in_receivable_currency")]
    public Money? PaypalFeeInReceivableCurrency { get; set; }

    /// <summary>The net amount that the payee's account is debited in the transaction currency. The net amount is calculated as <c>gross_amount</c> minus <c>paypal_fee</c> minus <c>platform_fees</c>.</summary>
    [JsonProperty("net_amount")]
    public Money? NetAmount { get; set; }

    /// <summary>The net amount that the payee's account is debited in the receivable currency. Returned only in cases when the receivable currency is different from transaction currency. Example 'CNY'.</summary>
    [JsonProperty("net_amount_in_receivable_currency")]
    public Money? NetAmountInReceivableCurrency { get; set; }

    /// <summary>An array of platform or partner fees, commissions, or brokerage fees for the refund.</summary>
    [JsonProperty("platform_fees")]
    public List<PlatformFee>? PlatformFees { get; set; }

    /// <summary>This indicates the details of the portion of service fees refunded.</summary>
    [JsonProperty("service_fees")]
    public List<ServiceFee>? ServiceFees { get; set; }

    /// <summary>An array of breakdown values for the net amount. Returned when the currency of the refund is different from the currency of the PayPal account where the payee holds their funds.</summary>
    [JsonProperty("net_amount_breakdown")]
    public List<NetAmountBreakdownItem>? NetAmountBreakdown { get; set; }

    /// <summary>The total amount refunded from the original capture to date. For example, if a payer makes a $100 purchase and was refunded $20 a week ago and was refunded $30 in this refund, the <c>gross_amount</c> is $30 for this refund and the <c>total_refunded_amount</c> is $50.</summary>
    [JsonProperty("total_refunded_amount")]
    public Money? TotalRefundedAmount { get; set; }
}
