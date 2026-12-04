namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The frequency at which the invoice is sent: Multiple recipient. Sent to multiple recipients. Batch. Sent in a batch. Regular single. Sent one time to a single recipient.</summary>
public static class InvoiceCreationFlow
{
    /// <summary>The invoice sent to multiple recipients.</summary>
    public const string MultipleRecipientsGroup = "MULTIPLE_RECIPIENTS_GROUP";

    /// <summary>The invoice sent as a batch.</summary>
    public const string Batch = "BATCH";

    /// <summary>The regular invoice sent to single recipient.</summary>
    public const string RegularSingle = "REGULAR_SINGLE";
}
