using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The display preference of the field.</summary>
public class DisplayPreference
{
    /// <summary>Indicates whether to show or hide the field.</summary>
    [JsonProperty("hidden")]
    public bool? Hidden { get; set; }
}
