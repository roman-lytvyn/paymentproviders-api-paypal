using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Is the fetch type invoice number or id.</summary>
public class Fetchtype
{
    /// <summary>Decides whether to use the number or the ID.</summary>
    [JsonProperty("fetch_id")]
    public bool? FetchId { get; set; }
}
