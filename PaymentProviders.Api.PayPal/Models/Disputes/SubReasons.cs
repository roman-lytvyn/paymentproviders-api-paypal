namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The sub-reason for the product issue.</summary>
public static class SubReasons
{
    /// <summary>The product was damaged.</summary>
    public const string Damaged = "DAMAGED";

    /// <summary>The product was different from what was expected.</summary>
    public const string Different = "DIFFERENT";

    /// <summary>The product had missing parts.</summary>
    public const string MissingParts = "MISSING_PARTS";

    /// <summary>Other.</summary>
    public const string Other = "OTHER";
}
