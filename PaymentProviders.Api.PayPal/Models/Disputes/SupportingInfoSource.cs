namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The source of the Information.</summary>
public static class SupportingInfoSource
{
    /// <summary>Information was submitted by the customer.</summary>
    public const string SubmittedByBuyer = "SUBMITTED_BY_BUYER";

    /// <summary>Information was submitted by the merchant.</summary>
    public const string SubmittedBySeller = "SUBMITTED_BY_SELLER";

    /// <summary>Information was submitted by the partner.</summary>
    public const string SubmittedByPartner = "SUBMITTED_BY_PARTNER";
}
