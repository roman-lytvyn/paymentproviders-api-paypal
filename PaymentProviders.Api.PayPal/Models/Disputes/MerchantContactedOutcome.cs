namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The outcome when the customer has contacted the merchant.</summary>
public static class MerchantContactedOutcome
{
    /// <summary>The merchant did not respond to the customer.</summary>
    public const string NoResponse = "NO_RESPONSE";

    /// <summary>The merchant agreed to fix the issue but did not fix it yet.</summary>
    public const string Fixed = "FIXED";

    /// <summary>The merchant has responded.</summary>
    public const string Responded = "RESPONDED";

    /// <summary>The merchant could not fix the issue.</summary>
    public const string NotFixed = "NOT_FIXED";
}
