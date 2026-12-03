using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

public class Subscriber
{
    /// <summary>The email address of the payer.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>The PayPal-assigned ID for the payer.</summary>
    [JsonProperty("payer_id")]
    public string? PayerId { get; set; }

    /// <summary>The name of the party.</summary>
    [JsonProperty("name")]
    public SubscriberName? Name { get; set; }

    /// <summary>The shipping details.</summary>
    [JsonProperty("shipping_address")]
    public SubscriptionShippingDetail? ShippingAddress { get; set; }

    /// <summary>The payment source used to fund the payment.</summary>
    [JsonProperty("payment_source")]
    public SubscriptionPaymentSourceResponse? PaymentSource { get; set; }
}
