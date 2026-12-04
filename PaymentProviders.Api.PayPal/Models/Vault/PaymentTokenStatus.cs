namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The status of the payment token.</summary>
public static class PaymentTokenStatus
{
    /// <summary>A setup token is initialized with minimal information, more data must be added to the setup-token to be vaulted</summary>
    public const string Created = "CREATED";

    /// <summary>A contingency on payer approval is required before the payment method can be saved.</summary>
    public const string PayerActionRequired = "PAYER_ACTION_REQUIRED";

    /// <summary>Setup token is ready to be vaulted. If a buyer approval contigency was returned, it is has been approved.</summary>
    public const string Approved = "APPROVED";

    /// <summary>The payment token has been vaulted.</summary>
    public const string Vaulted = "VAULTED";

    /// <summary>A vaulted payment method token has been tokenized for short term (one time) use.</summary>
    public const string Tokenized = "TOKENIZED";
}
