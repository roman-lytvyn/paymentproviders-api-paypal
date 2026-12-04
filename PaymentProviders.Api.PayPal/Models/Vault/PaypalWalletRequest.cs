using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A resource representing a request to vault PayPal Wallet.</summary>
public class PaypalWalletRequest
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
    public PaypalWalletRequestShipping? Shipping { get; set; }

    /// <summary>Create multiple payment tokens for the same payer, merchant/platform combination. Use this when the customer has not logged in at merchant/platform. The payment token thus generated, can then also be used to create the customer account at merchant/platform. Use this also when multiple payment tokens are required for the same payer, different customer at merchant/platform. This helps to identify customers distinctly even though they may share the same PayPal account. This only applies to PayPal payment source.</summary>
    [JsonProperty("permit_multiple_payment_tokens")]
    public bool? PermitMultiplePaymentTokens { get; set; }

    /// <summary>The usage type associated with a digital wallet payment token.</summary>
    /// <seealso cref="PaypalWalletRequestUsageType"/>
    [JsonProperty("usage_type")]
    public string? UsageType { get; set; }

    /// <summary>The customer type associated with a digital wallet payment token. This is to indicate whether the customer acting on the merchant / platform is either a business or a consumer.</summary>
    /// <seealso cref="PaypalWalletRequestCustomerType"/>
    [JsonProperty("customer_type")]
    public string? CustomerType { get; set; }

    /// <summary>The merchant level Recurring Billing plan metadata for the Billing Agreement.</summary>
    [JsonProperty("billing_plan")]
    public Plan? BillingPlan { get; set; }

    /// <summary>A resource representing an experience context of vault PayPal Wallet.</summary>
    [JsonProperty("experience_context")]
    public PaypalWalletExperienceContext? ExperienceContext { get; set; }
}
