using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>An array of payments registered against the invoice.</summary>
public class Payments
{
    /// <summary>The aggregated payment amounts against this invoice.</summary>
    [JsonProperty("paid_amount")]
    public Money? PaidAmount { get; set; }

    /// <summary>An array of payment details for the invoice. The payment details of the invoice like payment type, method, date, discount and transaction type.</summary>
    [JsonProperty("transactions")]
    public List<PaymentDetail>? Transactions { get; set; }
}
