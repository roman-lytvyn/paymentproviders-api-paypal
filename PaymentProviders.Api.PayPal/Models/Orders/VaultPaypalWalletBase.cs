using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Resource consolidating common request and response attributes for vaulting PayPal Wallet.</summary>
public class VaultPaypalWalletBase
{
    /// <summary>Defines how and when the payment source gets vaulted.</summary>
    [JsonProperty("store_in_vault")]
    public string? StoreInVault { get; set; }

    /// <summary>The description displayed to PayPal consumer on the approval flow for PayPal, as well as on the PayPal payment token management experience on PayPal.com.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Expected business/pricing model for the billing agreement.</summary>
    /// <seealso cref="VaultPaypalWalletBaseUsagePattern"/>
    [JsonProperty("usage_pattern")]
    public string? UsagePattern { get; set; }

    /// <summary>The shipping address for the Payer.</summary>
    [JsonProperty("shipping")]
    public ShippingDetail? Shipping { get; set; }

    /// <summary>The usage type associated with the PayPal payment token.</summary>
    /// <seealso cref="VaultPaypalWalletBaseUsageType"/>
    [JsonProperty("usage_type")]
    public string? UsageType { get; set; }

    /// <summary>The customer type associated with the PayPal payment token. This is to indicate whether the customer acting on the merchant / platform is either a business or a consumer.</summary>
    /// <seealso cref="VaultPaypalWalletBaseCustomerType"/>
    [JsonProperty("customer_type")]
    public string? CustomerType { get; set; }

    /// <summary>Create multiple payment tokens for the same payer, merchant/platform combination. Use this when the customer has not logged in at merchant/platform. The payment token thus generated, can then also be used to create the customer account at merchant/platform. Use this also when multiple payment tokens are required for the same payer, different customer at merchant/platform. This helps to identify customers distinctly even though they may share the same PayPal account. This only applies to PayPal payment source.</summary>
    [JsonProperty("permit_multiple_payment_tokens")]
    public bool? PermitMultiplePaymentTokens { get; set; }
}
