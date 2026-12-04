namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The merchant-proposed offer type for the dispute.</summary>
public static class OfferType
{
    /// <summary>The merchant must refund the customer without any item replacement or return. This offer type is valid in the inquiry phase and occurs when a merchant is willing to refund a specific amount. Buyer acceptance is needed for partial refund offers and dispute is auto closed for full refunds. Include the <c>offer_amount</c> but omit the <c>return_shipping_address</c> parameters from the make offer request.</summary>
    public const string Refund = "REFUND";

    /// <summary>The customer must return the item to the merchant and then merchant will refund the money. This offer type is valid in the inquiry phase and occurs when a merchant is willing to refund a specific amount and requires the customer to return the item. Include the <c>return_shipping_address</c> parameter and the <c>offer_amount</c> parameter in the make offer request.</summary>
    public const string RefundWithReturn = "REFUND_WITH_RETURN";

    /// <summary>The merchant must do a refund and then send a replacement item to the customer. This offer type is valid in the inquiry phase when a merchant is willing to refund a specific amount and send the replacement item. Include the <c>offer_amount</c> parameter in the make offer request.</summary>
    public const string RefundWithReplacement = "REFUND_WITH_REPLACEMENT";

    /// <summary>The merchant must send a replacement item to the customer with no additional refunds. This offer type is valid in the inquiry phase when a merchant is willing to replace the item without any refund. Omit the <c>offer_amount</c> parameter from the make offer request.</summary>
    public const string ReplacementWithoutRefund = "REPLACEMENT_WITHOUT_REFUND";
}
