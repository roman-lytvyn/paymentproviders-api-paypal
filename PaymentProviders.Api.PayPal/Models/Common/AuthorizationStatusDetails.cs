using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The details of the authorized payment status.</summary>
public class AuthorizationStatusDetails
{
    /// <summary>The reason why the authorized status is <c>PENDING</c>.</summary>
    /// <seealso cref="AuthorizationStatusDetailsReason"/>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
