namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The person or party who initiated or triggered the payment.</summary>
public static class PaymentInitiator
{
    /// <summary>Payment is initiated with the active engagement of the customer. e.g. a customer checking out on a merchant website.</summary>
    public const string Customer = "CUSTOMER";

    /// <summary>Payment is initiated by merchant on behalf of the customer without the active engagement of customer. e.g. a merchant charging the monthly payment of a subscription to the customer.</summary>
    public const string Merchant = "MERCHANT";
}
