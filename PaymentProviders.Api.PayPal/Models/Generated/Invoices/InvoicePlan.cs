using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The scheduling and recurrence configuration that defines when and how often invoices are automatically generated and sent to customers in a recurring series.</summary>
public class InvoicePlan
{
    /// <summary>The total number of billing cycles (invoices) that will be generated in this recurring series. Once all cycles are completed, the series automatically expires. Note: if not set, then the series will be indefinite.</summary>
    [JsonProperty("total_cycles")]
    public long? TotalCycles { get; set; }

    /// <summary>The billing frequency that determines the time interval between successive invoice generations. Defines how often invoices are sent to the customer (e.g., weekly, monthly, yearly).</summary>
    [JsonProperty("frequency")]
    public PlanFrequency? Frequency { get; set; }

    /// <summary>The date when the recurring series begins and the first invoice is generated. Must be specified in yyyy-MM-DD format and cannot be a past date. The start date must be either today or a future date. Note: If it is not explicitly passed then the system will assume current date as start series date.</summary>
    [JsonProperty("start_series_date")]
    public string? StartSeriesDate { get; set; }

    /// <summary>The calculated date when the next invoice in the series will be automatically generated and sent. This date is determined based on the frequency and the last invoice sent date.</summary>
    [JsonProperty("next_occurrence_date")]
    public string? NextOccurrenceDate { get; set; }

    /// <summary>The number of billing cycles (invoices) that have already been generated and sent in this recurring series. This counter increments with each invoice sent and helps track progress toward the total cycles.</summary>
    [JsonProperty("completed_cycles")]
    public long? CompletedCycles { get; set; }
}
