using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The date and time range. Filters invoices by creation date, invoice date, due date, and payment date.</summary>
public class DateTimeRange
{
    /// <summary>The start date of the range. Filters invoices by creation date, invoice date, due date, and payment date.</summary>
    [JsonProperty("start")]
    public string? Start { get; set; }

    /// <summary>The end date of the range. Filters invoices by creation date, invoice date, due date, and payment date. Note: The regular expression provides guidance but does not reject all invalid dates. Minimum length: 20. Maximum length: 64 Pattern: <c>^[0-9]{4}-(0[1-9]|1[0-2])-(0[1-9]|[1-2][0-9]|3[0-1])T,t:[0-5][0-9]:([0-5][0-9]|60)([.][0-9]+)?([Zz]|[+-][0-9]{2}:[0-9]{2})$</c></summary>
    [JsonProperty("end")]
    public string? End { get; set; }
}
