using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The date range. Filters invoices by creation date, invoice date, due date, and payment date.</summary>
public class DateRange
{
    /// <summary>The start date of the range. Filters invoices by creation date, invoice date, due date, and payment date.</summary>
    [JsonProperty("start")]
    public string? Start { get; set; }

    /// <summary>The end date of the range. Filters invoices by creation date, invoice date, due date, and payment date.</summary>
    [JsonProperty("end")]
    public string? End { get; set; }
}
