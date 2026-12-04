using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The email notification to send to the invoicer or payer on auto reminder configuration.</summary>
public class ReminderNotification
{
    /// <summary>Indicates whether to send a copy of the email to the merchant.</summary>
    [JsonProperty("send_to_invoicer")]
    public bool? SendToInvoicer { get; set; }
}
