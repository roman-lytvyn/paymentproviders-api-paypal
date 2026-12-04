namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The reason for the money movement.</summary>
public static class MoneyMovementReason
{
    /// <summary>The fee is for dispute settlement.</summary>
    public const string DisputeSettlementFee = "DISPUTE_SETTLEMENT_FEE";

    /// <summary>The money movement is for dispute settlement.</summary>
    public const string DisputeSettlement = "DISPUTE_SETTLEMENT";

    /// <summary>The money movement is for dispute fee which PayPal charges to sellers for facilitating the online dispute resolution process for transactions that are processed either through a buyer’s PayPal account or through a PayPal guest checkout.</summary>
    public const string DisputeFee = "DISPUTE_FEE";

    /// <summary>The money movement is for chargeback fee which PayPal charges to sellers for facilitating the chargeback process for transactions that are not processed either through a buyer’s PayPal account or through a guest checkout, and where the buyer pursues a chargeback for the transaction with their card issuer.</summary>
    public const string ChargebackFee = "CHARGEBACK_FEE";
}
