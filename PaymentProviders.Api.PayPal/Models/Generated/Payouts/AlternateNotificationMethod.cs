using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Captures additional notification modes to reach out to the receiver regarding this payment.</summary>
public class AlternateNotificationMethod
{
    /// <summary>The mobile phone number of the receiver.</summary>
    [JsonProperty("phone")]
    public Phone? Phone { get; set; }
}
