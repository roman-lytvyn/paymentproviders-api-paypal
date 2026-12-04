namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The action for which the evidence was requested or submitted.</summary>
public static class ActionInfoAction
{
    /// <summary>The evidence corresponds to action <c>acknowledge_return_item</c>.</summary>
    public const string AcknowledgeReturnItem = "ACKNOWLEDGE_RETURN_ITEM";

    /// <summary>The evidence corresponds to action <c>accept_claim</c>.</summary>
    public const string AcceptClaim = "ACCEPT_CLAIM";

    /// <summary>The evidence corresponds to action <c>provide_evidence</c>.</summary>
    public const string ProvideEvidence = "PROVIDE_EVIDENCE";

    /// <summary>The evidence corresponds to action <c>appeal</c>.</summary>
    public const string Appeal = "APPEAL";

    /// <summary>The evidence corresponds to action <c>cancel</c>.</summary>
    public const string Cancel = "CANCEL";

    /// <summary>The evidence corresponds to action <c>change_reason</c>.</summary>
    public const string ChangeReason = "CHANGE_REASON";

    /// <summary>The evidence corresponds to action <c>escalate</c>.</summary>
    public const string Escalate = "ESCALATE";
}
