using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>An array of merchant recurring invoices series. It includes HATEOAS links for navigation.</summary>
public class MultipleRecurringSeries
{
    /// <summary>The list of recurring invoices series that match the search criteria.</summary>
    [JsonProperty("recurring_invoices")]
    public List<RecurringSeries>? RecurringInvoices { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
