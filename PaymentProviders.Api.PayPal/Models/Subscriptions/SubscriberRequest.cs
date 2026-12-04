using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

public class SubscriberRequest
{
    /// <summary>The email address of the payer.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>The PayPal-assigned ID for the payer.</summary>
    [JsonProperty("payer_id")]
    public string? PayerId { get; set; }

    /// <summary>The name of the party.</summary>
    [JsonProperty("name")]
    public SubscriberRequestName? Name { get; set; }

    /// <summary>The phone number of the customer. Available only when you enable the Contact Telephone Number option in the Profile &amp; Settings for the merchant's PayPal account. The <c>phone.phone_number</c> supports only <c>national_number</c>.</summary>
    [JsonProperty("phone")]
    public VaultPhoneWithType? Phone { get; set; }

    /// <summary>The shipping details.</summary>
    [JsonProperty("shipping_address")]
    public SubscriptionShippingDetail? ShippingAddress { get; set; }

    /// <summary>The payment source definition. To be eligible to create subscription using debit or credit card, you will need to sign up here (https://www.paypal.com/bizsignup/entry/product/ppcp). Please note, its available only for non-3DS cards and for merchants in US and AU regions.</summary>
    [JsonProperty("payment_source")]
    public SubscriptionPaymentSource? PaymentSource { get; set; }
}
