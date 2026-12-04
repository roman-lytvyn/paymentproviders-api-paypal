using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Any service fee that is associated with the transaction.</summary>
public class ServiceFee
{
    /// <summary>The service fee amount for the transaction.</summary>
    [JsonProperty("amount")]
    public Money? Amount { get; set; }

    /// <summary>The type of service fee.</summary>
    [JsonProperty("service_fee_type")]
    public string? ServiceFeeType { get; set; }

    /// <summary>The service fee ID.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }
}
