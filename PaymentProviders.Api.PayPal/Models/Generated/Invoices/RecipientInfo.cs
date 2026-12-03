using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The billing and shipping information. Includes name, email, address, phone, and language.</summary>
public class RecipientInfo
{
    /// <summary>The billing information of the invoice recipient. Includes name, address, email, phone, and language.</summary>
    [JsonProperty("billing_info")]
    public BillingInfo? BillingInfo { get; set; }

    /// <summary>The recipient's shipping information. Includes the user's contact information, which includes name and address.</summary>
    [JsonProperty("shipping_info")]
    public ContactNameAddress? ShippingInfo { get; set; }
}
