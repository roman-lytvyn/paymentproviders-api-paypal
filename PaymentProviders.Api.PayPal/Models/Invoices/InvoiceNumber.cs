using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The invoice number.</summary>
public class InvoiceNumber
{
    /// <summary>The invoice number. If you omit this value, an auto-incremented number from the last number is used.</summary>
    [JsonProperty("invoice_number")]
    public string? InvoiceNumberValue { get; set; }

    /// <summary>Resource Id.</summary>
    [JsonProperty("invoice_id")]
    public string? InvoiceId { get; set; }
}
