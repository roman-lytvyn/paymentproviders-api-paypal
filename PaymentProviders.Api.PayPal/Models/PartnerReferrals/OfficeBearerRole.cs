namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Role of the person party played in the business.</summary>
public static class OfficeBearerRole
{
    /// <summary>The ceo.</summary>
    public const string Ceo = "CEO";

    /// <summary>The chairman.</summary>
    public const string Chairman = "CHAIRMAN";

    /// <summary>Director of the business</summary>
    public const string Director = "DIRECTOR";

    /// <summary>The secretary.</summary>
    public const string Secretary = "SECRETARY";

    /// <summary>The treasurer.</summary>
    public const string Treasurer = "TREASURER";

    /// <summary>The trustee.</summary>
    public const string Trustee = "TRUSTEE";
}
