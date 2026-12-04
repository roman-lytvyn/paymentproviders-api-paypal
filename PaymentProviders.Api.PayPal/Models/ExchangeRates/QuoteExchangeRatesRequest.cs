using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Request Object for quoting exchange rates.</summary>
public class QuoteExchangeRatesRequest
{
    /// <summary>Organization this managed account belongs to, in the partner's hierarchy, in the form of a path.</summary>
    [JsonProperty("organization")]
    public string? Organization { get; set; }

    /// <summary>Parameters required to request an exchange rate, passed in the quote_items array: base_currency base_amount quote_currency markup_percent fx_id.</summary>
    [JsonProperty("quote_items")]
    public List<QuoteItem>? QuoteItems { get; set; }
}
