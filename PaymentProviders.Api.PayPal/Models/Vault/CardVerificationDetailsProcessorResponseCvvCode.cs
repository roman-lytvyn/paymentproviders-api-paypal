namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The card verification value code for for Visa, Discover, Mastercard, or American Express.</summary>
public static class CardVerificationDetailsProcessorResponseCvvCode
{
    /// <summary>For Visa, Mastercard, Discover, or American Express, error - unrecognized or unknown response.</summary>
    public const string E = "E";

    /// <summary>For Visa, Mastercard, Discover, or American Express, invalid or null.</summary>
    public const string I = "I";

    /// <summary>For Visa, Mastercard, Discover, or American Express, the CVV2/CSC matches.</summary>
    public const string M = "M";

    /// <summary>For Visa, Mastercard, Discover, or American Express, the CVV2/CSC does not match.</summary>
    public const string N = "N";

    /// <summary>For Visa, Mastercard, Discover, or American Express, it was not processed.</summary>
    public const string P = "P";

    /// <summary>For Visa, Mastercard, Discover, or American Express, the service is not supported.</summary>
    public const string S = "S";

    /// <summary>For Visa, Mastercard, Discover, or American Express, unknown - the issuer is not certified.</summary>
    public const string U = "U";

    /// <summary>For Visa, Mastercard, Discover, or American Express, no response. For Maestro, the service is not available.</summary>
    public const string X = "X";

    /// <summary>For Visa, Mastercard, Discover, or American Express, error.</summary>
    public const string AllOthers = "All others";

    /// <summary>For Maestro, the CVV2 matched.</summary>
    public const string _0 = "0";

    /// <summary>For Maestro, the CVV2 did not match.</summary>
    public const string _1 = "1";

    /// <summary>For Maestro, the merchant has not implemented CVV2 code handling.</summary>
    public const string _2 = "2";

    /// <summary>For Maestro, the merchant has indicated that CVV2 is not present on card.</summary>
    public const string _3 = "3";

    /// <summary>For Maestro, the service is not available.</summary>
    public const string _4 = "4";
}
