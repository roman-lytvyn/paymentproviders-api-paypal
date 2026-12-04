using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Product variants such as size, color, or material presented to customers during checkout. Each variant (e.g., "Size") can have up to 10 options (e.g., "S", "M", "L", "XL"). Supports up to 5 variants total. One variant can be designated as primary to enable different prices per option.</summary>
public class Variants
{
    /// <summary>List of variant dimensions available for this product. Each dimension can have multiple options.</summary>
    [JsonProperty("dimensions")]
    public List<Dimension>? Dimensions { get; set; }
}
