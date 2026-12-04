namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The event-related actor.</summary>
public static class OfferHistoryActor
{
    /// <summary>The actor is the customer.</summary>
    public const string Buyer = "BUYER";

    /// <summary>The actor is the merchant.</summary>
    public const string Seller = "SELLER";
}
