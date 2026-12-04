using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

public class VaultPaypalWalletResponse
{
    /// <summary>The description displayed to the consumer on the approval flow for a digital wallet, as well as on the merchant view of the payment token management experience. exp: PayPal.com.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Expected business/charge model for the billing agreement.</summary>
    /// <seealso cref="UsagePattern"/>
    [JsonProperty("usage_pattern")]
    public string? UsagePattern { get; set; }

    /// <summary>The shipping details.</summary>
    [JsonProperty("shipping")]
    public PaypalWalletResponseShipping? Shipping { get; set; }

    /// <summary>Create multiple payment tokens for the same payer, merchant/platform combination. Use this when the customer has not logged in at merchant/platform. The payment token thus generated, can then also be used to create the customer account at merchant/platform. Use this also when multiple payment tokens are required for the same payer, different customer at merchant/platform. This helps to identify customers distinctly even though they may share the same PayPal account. This only applies to PayPal payment source.</summary>
    [JsonProperty("permit_multiple_payment_tokens")]
    public bool? PermitMultiplePaymentTokens { get; set; }

    /// <summary>The usage type associated with a digital wallet payment token.</summary>
    /// <seealso cref="VaultPaypalWalletResponseUsageType"/>
    [JsonProperty("usage_type")]
    public string? UsageType { get; set; }

    /// <summary>The customer type associated with a digital wallet payment token. This is to indicate whether the customer acting on the merchant / platform is either a business or a consumer.</summary>
    /// <seealso cref="VaultPaypalWalletResponseCustomerType"/>
    [JsonProperty("customer_type")]
    public string? CustomerType { get; set; }

    /// <summary>The email address of the payer.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>The PayPal-assigned ID for the payer.</summary>
    [JsonProperty("payer_id")]
    public string? PayerId { get; set; }

    /// <summary>The name of the party.</summary>
    [JsonProperty("name")]
    public PaypalWalletResponseName? Name { get; set; }

    /// <summary>The phone number of the customer. Available only when you enable the Contact Telephone Number option in the Profile &amp; Settings for the merchant's PayPal account. The <c>phone.phone_number</c> supports only <c>national_number</c>.</summary>
    [JsonProperty("phone")]
    public VaultPhoneWithType? Phone { get; set; }

    /// <summary>The portable international postal address. Maps to AddressValidationMetadata and HTML 5.1 Autofilling form controls: the autocomplete attribute.</summary>
    [JsonProperty("address")]
    public PaypalWalletResponseAddress? Address { get; set; }

    /// <summary>The account identifier for a PayPal account.</summary>
    [JsonProperty("account_id")]
    public string? AccountId { get; set; }

    /// <summary>The phone number, in its canonical international E.164 numbering plan format.</summary>
    [JsonProperty("phone_number")]
    public Phone? PhoneNumber { get; set; }
}
