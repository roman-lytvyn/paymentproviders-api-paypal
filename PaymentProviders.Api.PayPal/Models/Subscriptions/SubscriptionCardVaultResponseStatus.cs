namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The vault status.</summary>
public static class SubscriptionCardVaultResponseStatus
{
    /// <summary>The payment source has been saved in your customer's vault. This vault status reflects <c>/v3/vault</c> status.</summary>
    public const string Vaulted = "VAULTED";

    /// <summary>DEPRECATED. The payment source has been saved in your customer's vault. This status applies to deprecated integration patterns and will not be returned for v3/vault integrations.</summary>
    public const string Created = "CREATED";

    /// <summary>Customer has approved the action of saving the specified payment_source into their vault. Use v3/vault/payment-tokens with given setup_token to save the payment source in the vault</summary>
    public const string Approved = "APPROVED";
}
