namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Transactions status result identifier. The outcome of the issuer's authentication.</summary>
public static class ParesStatus
{
    /// <summary>Successful authentication.</summary>
    public const string Y = "Y";

    /// <summary>Failed authentication / account not verified / transaction denied.</summary>
    public const string N = "N";

    /// <summary>Unable to complete authentication.</summary>
    public const string U = "U";

    /// <summary>Successful attempts transaction.</summary>
    public const string A = "A";

    /// <summary>Challenge required for authentication.</summary>
    public const string C = "C";

    /// <summary>Authentication rejected (merchant must not submit for authorization).</summary>
    public const string R = "R";

    /// <summary>Challenge required; decoupled authentication confirmed.</summary>
    public const string D = "D";

    /// <summary>Informational only; 3DS requestor challenge preference acknowledged.</summary>
    public const string I = "I";
}
