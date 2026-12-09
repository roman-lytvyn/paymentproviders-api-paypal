using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Search filters - to retrieve recurring invoices series. Note:This API currently supports only one criterion for range queries, so specify only one of the following criteria: creation_date_range or next_occurrence_date_range.</summary>
public class RecurringSeriesSearchFilters
{
    /// <summary>The 3-character ISO-4217 currency code that identifies the currency.</summary>
    /// <seealso cref="PayPalCurrencies"/>
    [JsonProperty("currency_code")]
    public string? CurrencyCode { get; set; }

    /// <summary>An array of recurring invoice series status.</summary>
    /// <seealso cref="RecurringStatus"/>
    [JsonProperty("status")]
    public List<string>? Status { get; set; }

    /// <summary>Indicates whether to list merchant-archived recurring invoice series in the response. If 'true', the response lists only merchant-archived invoices. If 'false', the response lists only unarchived invoices. If 'null', the response defaults to false.</summary>
    [JsonProperty("archived")]
    public bool? Archived { get; set; }

    /// <summary>The date and time range. Filters invoices by creation date, invoice date, due date, and payment date.</summary>
    [JsonProperty("creation_date_range")]
    public DateTimeRange? CreationDateRange { get; set; }

    /// <summary>The date range. Filters invoices by creation date, invoice date, due date, and payment date.</summary>
    [JsonProperty("next_occurrence_date_range")]
    public DateRange? NextOccurrenceDateRange { get; set; }

    /// <summary>The amount range.</summary>
    [JsonProperty("total_amount_range")]
    public AmountRange? TotalAmountRange { get; set; }
}
