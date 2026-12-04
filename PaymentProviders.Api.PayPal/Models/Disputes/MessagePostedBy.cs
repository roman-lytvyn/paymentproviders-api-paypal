namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Indicates whether the customer, merchant, or dispute arbiter posted the message.</summary>
public static class MessagePostedBy
{
    /// <summary>The customer posted the message.</summary>
    public const string Buyer = "BUYER";

    /// <summary>The merchant posted the message.</summary>
    public const string Seller = "SELLER";

    /// <summary>The arbiter of the dispute posted the message.</summary>
    public const string Arbiter = "ARBITER";
}
