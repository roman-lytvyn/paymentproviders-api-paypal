using System.Collections.Generic;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Optional query parameters of <c>InvoiceReminders.ListAsync</c>.</summary>
public class InvoiceRemindersListOptions
{
    /// <summary>Filters reminder configurations by reminder type. If not provided, all reminder configurations (BEFORE_DUE and AFTER_DUE) are returned.</summary>
    /// <seealso cref="InvoiceRemindersListType"/>
    public string? Type { get; set; }

    internal IDictionary<string, string> ToQuery() =>
        PayPalQuery.From(null)
            .Add("type", Type)
            .Values;
}
