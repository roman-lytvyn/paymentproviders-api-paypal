using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The return details for the product.</summary>
public class ReturnDetails
{
    /// <summary>The date and time when the product was returned, Internet date and time format.</summary>
    [JsonProperty("return_time")]
    public string? ReturnTime { get; set; }

    /// <summary>The method that the customer used to return the product.</summary>
    /// <seealso cref="ReturnDetailsMode"/>
    [JsonProperty("mode")]
    public string? Mode { get; set; }

    /// <summary>Indicates whether customer has the return receipt.</summary>
    [JsonProperty("receipt")]
    public bool? Receipt { get; set; }

    /// <summary>The confirmation number for the item return.</summary>
    [JsonProperty("return_confirmation_number")]
    public string? ReturnConfirmationNumber { get; set; }

    /// <summary>If <c>true</c>, indicates that the item was returned but the seller refused to accept the return and if <c>false</c>, indicates the item was not attempted to return.</summary>
    [JsonProperty("returned")]
    public bool? Returned { get; set; }
}
