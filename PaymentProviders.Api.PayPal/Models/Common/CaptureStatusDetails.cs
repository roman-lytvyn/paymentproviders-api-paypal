using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The details of the captured payment status.</summary>
public class CaptureStatusDetails
{
    /// <summary>The reason why the captured payment status is <c>PENDING</c> or <c>DENIED</c>.</summary>
    /// <seealso cref="CaptureStatusDetailsReason"/>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
