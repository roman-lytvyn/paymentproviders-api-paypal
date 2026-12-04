using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A recurring invoice series that automatically generates and sends invoices to customers on a scheduled basis. Contains all configuration, status, and metadata for the series.</summary>
public class RecurringSeries
{
    /// <summary>The unique identifier for the recurring invoice series. This ID is used to reference and manage the series in all API operations.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The lifecycle status of a recurring invoice series. Determines the operational state and whether invoices are actively being generated.</summary>
    /// <seealso cref="RecurringStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The scheduling and recurrence configuration that defines when and how often invoices are automatically generated and sent to customers in a recurring series.</summary>
    [JsonProperty("plan_detail")]
    public InvoicePlan? PlanDetail { get; set; }

    /// <summary>Comprehensive information about a recurring invoice series, including invoice details, participant information, line items, and amount calculations.</summary>
    [JsonProperty("recurring_info")]
    public RecurringInfo? RecurringInfo { get; set; }

    /// <summary>Audit and tracking information for the recurring series, including creation timestamp, last update timestamp and cancellation information if applicable.</summary>
    [JsonProperty("metadata")]
    public RecurringMetadata? Metadata { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
