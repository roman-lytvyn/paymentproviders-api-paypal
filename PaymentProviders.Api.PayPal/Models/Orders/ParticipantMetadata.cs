using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Profile information of the sender or receiver.</summary>
public class ParticipantMetadata
{
    /// <summary>The consumer's IP address, which can be represented in either IPv4 or IPv6 format.</summary>
    [JsonProperty("ip_address")]
    public string? IpAddress { get; set; }
}
