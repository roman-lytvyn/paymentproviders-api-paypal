using System.Collections.Generic;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Optional query parameters of <c>Invoices.UpdateAsync</c>.</summary>
public class InvoicesUpdateOptions
{
    /// <summary>Indicates whether to send the invoice update notification to the recipient.</summary>
    public bool? SendToRecipient { get; set; }

    /// <summary>Indicates whether to send the invoice update notification to the merchant.</summary>
    public bool? SendToInvoicer { get; set; }

    internal IDictionary<string, string> ToQuery() =>
        PayPalQuery.From(null)
            .Add("send_to_recipient", SendToRecipient)
            .Add("send_to_invoicer", SendToInvoicer)
            .Values;
}
