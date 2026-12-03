using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The invoicing refund details. Includes the refund type, date, amount, and method.</summary>
public class Refunds
{
    /// <summary>The aggregated refund amounts.</summary>
    [JsonProperty("refund_amount")]
    public Money? RefundAmount { get; set; }

    /// <summary>An array of refund details for the invoice. Includes the refund type, date, amount, and method.</summary>
    [JsonProperty("transactions")]
    public List<RefundDetail>? Transactions { get; set; }
}
