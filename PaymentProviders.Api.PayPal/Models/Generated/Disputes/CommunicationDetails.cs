using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The contact details that a merchant provides to the customer to use to share their evidence documents.</summary>
public class CommunicationDetails
{
    /// <summary>The email address that is provided by the merchant where the customer can share the evidences.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>The merchant provided notes that are visible to both the customer and PayPal.</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }

    /// <summary>The date and time when the contact details were posted, in Internet date and time format.</summary>
    [JsonProperty("time_posted")]
    public string? TimePosted { get; set; }
}
