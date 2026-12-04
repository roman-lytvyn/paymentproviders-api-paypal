using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The audit metadata. Captures all invoicing actions on create, send, update, and cancel.</summary>
public class Metadata
{
    /// <summary>The date and time when the resource was created, in Internet date and time format.</summary>
    [JsonProperty("create_time")]
    public string? CreateTime { get; set; }

    /// <summary>The email address of the account that created the resource.</summary>
    [JsonProperty("created_by")]
    public string? CreatedBy { get; set; }

    /// <summary>The date and time when the resource was last edited, in Internet date and time format.</summary>
    [JsonProperty("last_update_time")]
    public string? LastUpdateTime { get; set; }

    /// <summary>The email address of the account that last edited the resource.</summary>
    [JsonProperty("last_updated_by")]
    public string? LastUpdatedBy { get; set; }

    /// <summary>The date and time when the resource was canceled, in Internet date and time format.</summary>
    [JsonProperty("cancel_time")]
    public string? CancelTime { get; set; }

    /// <summary>The actor who canceled the resource.</summary>
    [JsonProperty("cancelled_by")]
    public string? CancelledBy { get; set; }

    /// <summary>The date and time when the resource was first sent, in Internet date and time format.</summary>
    [JsonProperty("first_sent_time")]
    public string? FirstSentTime { get; set; }

    /// <summary>The date and time when the resource was last sent, in Internet date and time format.</summary>
    [JsonProperty("last_sent_time")]
    public string? LastSentTime { get; set; }

    /// <summary>The email address of the account that last sent the resource.</summary>
    [JsonProperty("last_sent_by")]
    public string? LastSentBy { get; set; }

    /// <summary>The flow variation that created this invoice.</summary>
    /// <seealso cref="InvoiceCreationFlow"/>
    [JsonProperty("created_by_flow")]
    public string? CreatedByFlow { get; set; }

    /// <summary>The URL for the invoice payer view hosted on paypal.com.</summary>
    [JsonProperty("recipient_view_url")]
    public string? RecipientViewUrl { get; set; }

    /// <summary>The URL for the invoice merchant view hosted on paypal.com.</summary>
    [JsonProperty("invoicer_view_url")]
    public string? InvoicerViewUrl { get; set; }
}
