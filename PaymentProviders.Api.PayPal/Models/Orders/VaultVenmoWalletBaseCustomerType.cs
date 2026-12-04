namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The customer type associated with the Venmo payment token. This is to indicate whether the customer acting on the merchant / platform is either a business or a consumer.</summary>
public static class VaultVenmoWalletBaseCustomerType
{
    /// <summary>The customer vaulting the Venmo payment token is a consumer on the merchant / platform.</summary>
    public const string Consumer = "CONSUMER";

    /// <summary>The customer vaulting the Venmo payment token is a business on merchant / platform.</summary>
    public const string Business = "BUSINESS";
}
