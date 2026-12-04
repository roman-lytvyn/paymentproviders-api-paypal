using System.Collections.Generic;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Optional query parameters of <c>Reports.GetBalancesAsync</c>.</summary>
public class ReportsGetBalancesOptions
{
    /// <summary>List balances in the response at the date time provided, will return the last refreshed balance in the system when not provided.</summary>
    public string? AsOfTime { get; set; }

    /// <summary>Filters the transactions in the response by a three-character ISO-4217 currency code for the PayPal transaction currency.</summary>
    public string? CurrencyCode { get; set; }

    internal IDictionary<string, string> ToQuery() =>
        PayPalQuery.From(null)
            .Add("as_of_time", AsOfTime)
            .Add("currency_code", CurrencyCode)
            .Values;
}
