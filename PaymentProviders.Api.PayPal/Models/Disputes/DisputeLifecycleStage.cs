namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The stage in the dispute lifecycle.</summary>
public static class DisputeLifecycleStage
{
    /// <summary>A customer and merchant interact in an attempt to resolve a dispute without escalation to PayPal. Occurs when the customer: Has not received goods or a service. Reports that the received goods or service are not as described. Needs more details, such as a copy of the transaction or a receipt.</summary>
    public const string Inquiry = "INQUIRY";

    /// <summary>A customer or merchant escalates an inquiry to a claim, which authorizes PayPal to investigate the case and make a determination. Occurs only when the dispute channel is <c>INTERNAL</c>. This stage is a PayPal dispute lifecycle stage and not a credit card or debit card chargeback. All notes that the customer sends in this stage are visible to PayPal agents only. The customer must wait for PayPal’s response before the customer can take further action. In this stage, PayPal shares dispute details with the merchant, who can complete one of these actions: Accept the claim. Submit evidence to challenge the claim. Make an offer to the customer to resolve the claim.</summary>
    public const string Chargeback = "CHARGEBACK";

    /// <summary>The first appeal stage for merchants. A merchant can appeal a chargeback if PayPal's decision is not in the merchant's favor. If the merchant does not appeal within the appeal period, PayPal considers the case resolved.</summary>
    public const string PreArbitration = "PRE_ARBITRATION";

    /// <summary>The second appeal stage for merchants. A merchant can appeal a dispute for a second time if the first appeal was denied. If the merchant does not appeal within the appeal period, the case returns to a resolved status in pre-arbitration stage.</summary>
    public const string Arbitration = "ARBITRATION";
}
