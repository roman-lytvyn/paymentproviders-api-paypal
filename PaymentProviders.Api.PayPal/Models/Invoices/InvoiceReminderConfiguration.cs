using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Invoice reminder configuration object to specify the frequency, reminder type and other params related to invoice auto reminder configuration.</summary>
public class InvoiceReminderConfiguration
{
    /// <summary>Represents the auto reminder configuration id.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The type of the auto reminder configuration.</summary>
    /// <seealso cref="ReminderType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The status of the auto reminder configuration.</summary>
    /// <seealso cref="ActivationStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Defines the time interval used to determine when a reminder is sent relative to the invoice due date. The interval consists of a unit (for example, DAY) and a numeric value that specifies how many units before or after the due date the reminder is triggered.</summary>
    [JsonProperty("interval")]
    public ReminderInterval? Interval { get; set; }

    /// <summary>The repetition at which the auto reminder has to be set. Note: For <c>BEFORE_DUE</c> reminder type, repetition is always one.</summary>
    [JsonProperty("repetition")]
    public long? Repetition { get; set; }

    /// <summary>The email notification to send to the invoicer or payer on auto reminder configuration.</summary>
    [JsonProperty("notification")]
    public ReminderNotification? Notification { get; set; }

    /// <summary>Invoice auto reminder configuration metadata.</summary>
    [JsonProperty("metadata")]
    public ReminderMetadata? Metadata { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
