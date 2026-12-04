namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The source of the evidence.</summary>
public static class EvidenceSource
{
    /// <summary>PayPal requested evidence from the customer.</summary>
    public const string RequestedFromBuyer = "REQUESTED_FROM_BUYER";

    /// <summary>PayPal requested evidence from the merchant.</summary>
    public const string RequestedFromSeller = "REQUESTED_FROM_SELLER";

    /// <summary>Evidence was submitted by the customer.</summary>
    public const string SubmittedByBuyer = "SUBMITTED_BY_BUYER";

    /// <summary>Evidence was submitted by the merchant.</summary>
    public const string SubmittedBySeller = "SUBMITTED_BY_SELLER";

    /// <summary>Evidence was submitted by the partner.</summary>
    public const string SubmittedByPartner = "SUBMITTED_BY_PARTNER";
}
