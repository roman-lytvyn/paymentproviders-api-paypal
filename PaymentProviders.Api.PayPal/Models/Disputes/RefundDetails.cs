using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The refund details.</summary>
public class RefundDetails
{
    /// <summary>The maximum refundable amount.</summary>
    [JsonProperty("allowed_refund_amount")]
    public Money? AllowedRefundAmount { get; set; }

    /// <summary>An array of refund transactions associated with the dispute.</summary>
    [JsonProperty("transactions")]
    public List<RefundTransaction>? Transactions { get; set; }
}
