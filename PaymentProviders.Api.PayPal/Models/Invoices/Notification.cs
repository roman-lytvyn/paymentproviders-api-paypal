using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The email or SMS notification to send to the invoicer or payer on sending an invoice.</summary>
public class Notification
{
    /// <summary>The subject of the email that is sent as a notification to the recipient. Note: User-provided values for this field will not be honored and the subject will always be defaulted to a system-defined value.</summary>
    [JsonProperty("subject")]
    public string? Subject { get; set; }

    /// <summary>A note to the payer. Note: User-provided values for this field will not be honored and the note will always be defaulted to a system-defined value.</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }

    /// <summary>Indicates whether to send a copy of the email to the merchant.</summary>
    [JsonProperty("send_to_invoicer")]
    public bool? SendToInvoicer { get; set; }

    /// <summary>Indicates whether to send a copy of the email to the recipient.</summary>
    [JsonProperty("send_to_recipient")]
    public bool? SendToRecipient { get; set; }

    /// <summary>An array of one or more CC: emails to which notifications are sent. If you omit this parameter, a notification is sent to all CC: email addresses that are part of the invoice. Note: Valid values are email addresses in the <c>additional_recipients</c> value associated with the invoice.</summary>
    [JsonProperty("additional_recipients")]
    public List<string>? AdditionalRecipients { get; set; }
}
