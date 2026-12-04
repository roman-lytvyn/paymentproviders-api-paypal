using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Defines the time interval used to determine when a reminder is sent relative to the invoice due date. The interval consists of a unit (for example, DAY) and a numeric value that specifies how many units before or after the due date the reminder is triggered.</summary>
public class ReminderInterval
{
    /// <summary>Defines the recurrence unit of time for sending automatic reminders.</summary>
    [JsonProperty("unit")]
    public string? Unit { get; set; }

    /// <summary>The number of time units before or after the invoice due date when the reminder is sent. Minimum value is 1 and maximum value is 7.</summary>
    [JsonProperty("value")]
    public long? Value { get; set; }
}
