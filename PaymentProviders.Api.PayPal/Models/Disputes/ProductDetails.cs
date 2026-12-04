using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The product information.</summary>
public class ProductDetails
{
    /// <summary>The product description.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Indicates whether the product was, or was not, received or returned.</summary>
    /// <seealso cref="ProductDetailsProductReceived"/>
    [JsonProperty("product_received")]
    public string? ProductReceived { get; set; }

    /// <summary>The date and time when product was delivered.</summary>
    [JsonProperty("product_received_time")]
    public string? ProductReceivedTime { get; set; }

    /// <summary>The expected delivery date and time of the product.</summary>
    [JsonProperty("expected_delivery_date")]
    public string? ExpectedDeliveryDate { get; set; }

    /// <summary>An array of sub-reasons for the product issue.</summary>
    /// <seealso cref="SubReasons"/>
    [JsonProperty("sub_reasons")]
    public List<string>? SubReasons { get; set; }

    /// <summary>The URL where the customer purchased the product.</summary>
    [JsonProperty("purchase_url")]
    public string? PurchaseUrl { get; set; }

    /// <summary>The return details for the product.</summary>
    [JsonProperty("return_details")]
    public ReturnDetails? ReturnDetails { get; set; }
}
