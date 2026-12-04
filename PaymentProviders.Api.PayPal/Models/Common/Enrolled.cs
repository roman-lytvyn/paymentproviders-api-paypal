namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Status of Authentication eligibility.</summary>
public static class Enrolled
{
    /// <summary>Yes. The bank is participating in 3-D Secure protocol and will return the ACSUrl.</summary>
    public const string Y = "Y";

    /// <summary>No. The bank is not participating in 3-D Secure protocol.</summary>
    public const string N = "N";

    /// <summary>Unavailable. The DS or ACS is not available for authentication at the time of the request.</summary>
    public const string U = "U";

    /// <summary>Bypass. The merchant authentication rule is triggered to bypass authentication.</summary>
    public const string B = "B";
}
