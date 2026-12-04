namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The refund type proposed by the merchant for the dispute.</summary>
public static class AcceptClaimType
{
    /// <summary>The merchant must refund the customer without any item replacement or return. This type is applicable when a merchant is willing to refund the entire dispute amount without any further action from customer. Omit the <c>refund_amount</c> and <c>return_shipping_address</c> parameters from the accept claim call.</summary>
    public const string Refund = "REFUND";

    /// <summary>The customer must return the item to the merchant and then merchant will refund the money. This type is applicable when a merchant is willing to refund the dispute amount and requires the customer to return the item. Include the <c>return_shipping_address</c> parameter in but omit the <c>refund_amount</c> parameter from the accept claim call.</summary>
    public const string RefundWithReturn = "REFUND_WITH_RETURN";

    /// <summary>The merchant proposes a partial refund for the dispute.This type is applicable when a merchant is willing to refund an amount lesser than dispute amount. Include the <c>refund_amount</c> parameter.</summary>
    public const string PartialRefund = "PARTIAL_REFUND";

    /// <summary>The customer must return the item to the merchant and then merchant will refund the money. This type is applicable when a merchant is willing to refund the dispute amount and requires the customer to return the item using the shipment label provided by the merchant. Include the <c>return_shipment_info</c> and <c>return_shipping_address</c> parameter in but omit the <c>refund_amount</c> parameter from the accept claim call.</summary>
    public const string RefundWithReturnShipmentLabel = "REFUND_WITH_RETURN_SHIPMENT_LABEL";
}
