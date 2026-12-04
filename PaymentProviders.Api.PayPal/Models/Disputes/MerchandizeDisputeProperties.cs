using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The customer-provided merchandise issue details for the dispute.</summary>
public class MerchandizeDisputeProperties
{
    /// <summary>The issue type.</summary>
    /// <seealso cref="MerchandizeDisputePropertiesIssueType"/>
    [JsonProperty("issue_type")]
    public string? IssueType { get; set; }

    /// <summary>The product information.</summary>
    [JsonProperty("product_details")]
    public ProductDetails? ProductDetails { get; set; }

    /// <summary>The service details.</summary>
    [JsonProperty("service_details")]
    public ServiceDetails? ServiceDetails { get; set; }

    /// <summary>The cancellation details.</summary>
    [JsonProperty("cancellation_details")]
    public CancellationDetails? CancellationDetails { get; set; }

    /// <summary>The return address for the item. Required when the customer must return an item to the merchant for the <c>MERCHANDISE_OR_SERVICE_NOT_AS_DESCRIBED</c> dispute reason.</summary>
    [JsonProperty("return_shipping_address")]
    public DisputeAddressPortable? ReturnShippingAddress { get; set; }
}
