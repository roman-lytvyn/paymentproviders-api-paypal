using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Search criteria - to search recurring invoices series.</summary>
public class RecurringSeriesSearchData
{
    /// <summary>Describes the search text, which will be used to check if this particular search_text present in any of the recurring invoice series fields, specified by search_fields.</summary>
    [JsonProperty("search_text")]
    public string? SearchText { get; set; }

    /// <summary>Describes the set of fields on which the search will be performed. Note: If <c>search_fields</c> is provided with a single value 'ALL', the search will be performed across all the available fields in [search fields] (/recurring_series_free_text_search_fields.json).</summary>
    /// <seealso cref="RecurringSeriesFreeTextSearchFields"/>
    [JsonProperty("search_fields")]
    public List<string>? SearchFields { get; set; }

    /// <summary>Search filters - to retrieve recurring invoices series. Note:This API currently supports only one criterion for range queries, so specify only one of the following criteria: creation_date_range or next_occurrence_date_range.</summary>
    [JsonProperty("search_filters")]
    public RecurringSeriesSearchFilters? SearchFilters { get; set; }
}
