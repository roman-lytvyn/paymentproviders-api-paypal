using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Allows customers to change the quantity of this item during checkout.</summary>
public class AdjustableQuantity
{
    /// <summary>The maximum quantity customers can select. Must be between 1 and 100. Setting this value enables the quantity picker at checkout.</summary>
    [JsonProperty("maximum")]
    public long? Maximum { get; set; }
}
