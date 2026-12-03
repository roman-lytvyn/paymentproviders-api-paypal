using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The auto cancellation details for the invoice. If the payer does not pay by the specified date, the invoice is automatically cancelled.</summary>
public class AutoCancellation
{
    /// <summary>The date by which the invoice is automatically cancelled if unpaid, in Internet date and time format. For example, *yyyy*-*MM*-*dd*T*z*.</summary>
    [JsonProperty("cancel_by_date")]
    public string? CancelByDate { get; set; }

    /// <summary>Indicates whether the particular rule is applied or not.</summary>
    [JsonProperty("is_applied")]
    public bool? IsApplied { get; set; }
}
