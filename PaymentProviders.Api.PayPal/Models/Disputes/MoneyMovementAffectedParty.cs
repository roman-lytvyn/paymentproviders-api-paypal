namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The affected party in the money movement.</summary>
public static class MoneyMovementAffectedParty
{
    /// <summary>The money movement is related to the seller.</summary>
    public const string Seller = "SELLER";

    /// <summary>The money movement is related to the buyer.</summary>
    public const string Buyer = "BUYER";

    /// <summary>The money movement is related to the payment processing tenants such as PayPal, Venmo, Braintree etc.</summary>
    public const string PaymentProcessor = "PAYMENT_PROCESSOR";
}
