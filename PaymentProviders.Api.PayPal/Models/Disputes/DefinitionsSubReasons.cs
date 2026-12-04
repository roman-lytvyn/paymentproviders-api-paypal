namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The sub-reason for the service issue.</summary>
public static class DefinitionsSubReasons
{
    /// <summary>The service was damaged.</summary>
    public const string Damaged = "DAMAGED";

    /// <summary>The service was different from what was expected.</summary>
    public const string Different = "DIFFERENT";

    /// <summary>The service was incomplete.</summary>
    public const string Incomplete = "INCOMPLETE";

    /// <summary>Other.</summary>
    public const string Other = "OTHER";
}
