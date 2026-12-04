using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The cancellation details.</summary>
public class CancellationDetails
{
    /// <summary>The date and time of the cancellation, in Internet date and time format.</summary>
    [JsonProperty("cancellation_date")]
    public string? CancellationDate { get; set; }

    /// <summary>The cancellation number.</summary>
    [JsonProperty("cancellation_number")]
    public string? CancellationNumber { get; set; }

    /// <summary>Indicates whether the dispute was canceled.</summary>
    [JsonProperty("cancelled")]
    public bool? Cancelled { get; set; }

    /// <summary>Indicates the mode used for order cancellation.</summary>
    /// <seealso cref="CancellationDetailsCancellationMode"/>
    [JsonProperty("cancellation_mode")]
    public string? CancellationMode { get; set; }
}
