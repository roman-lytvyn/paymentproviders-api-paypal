namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The address verification code for Visa, Discover, Mastercard, or American Express transactions.</summary>
public static class CardVerificationDetailsProcessorResponseAvsCode
{
    /// <summary>For Visa, Mastercard, or Discover transactions, the address matches but the zip code does not match. For American Express transactions, the card holder address is correct.</summary>
    public const string A = "A";

    /// <summary>For Visa, Mastercard, or Discover transactions, the address matches. International A.</summary>
    public const string B = "B";

    /// <summary>For Visa, Mastercard, or Discover transactions, no values match. International N.</summary>
    public const string C = "C";

    /// <summary>For Visa, Mastercard, or Discover transactions, the address and postal code match. International X.</summary>
    public const string D = "D";

    /// <summary>For Visa, Mastercard, or Discover transactions, not allowed for Internet or phone transactions. For American Express card holder, the name is incorrect but the address and postal code match.</summary>
    public const string E = "E";

    /// <summary>For Visa, Mastercard, or Discover transactions, the address and postal code match. UK-specific X. For American Express card holder, the name is incorrect but the address matches.</summary>
    public const string F = "F";

    /// <summary>For Visa, Mastercard, or Discover transactions, global is unavailable. Nothing matches.</summary>
    public const string G = "G";

    /// <summary>For Visa, Mastercard, or Discover transactions, international is unavailable. Not applicable.</summary>
    public const string I = "I";

    /// <summary>For Visa, Mastercard, or Discover transactions, the address and postal code match. For American Express card holder, the name, address, and postal code match.</summary>
    public const string M = "M";

    /// <summary>For Visa, Mastercard, or Discover transactions, nothing matches. For American Express card holder, the address and postal code are both incorrect.</summary>
    public const string N = "N";

    /// <summary>For Visa, Mastercard, or Discover transactions, postal international Z. Postal code only.</summary>
    public const string P = "P";

    /// <summary>For Visa, Mastercard, or Discover transactions, re-try the request. For American Express, the system is unavailable.</summary>
    public const string R = "R";

    /// <summary>For Visa, Mastercard, Discover, or American Express, the service is not supported.</summary>
    public const string S = "S";

    /// <summary>For Visa, Mastercard, or Discover transactions, the service is unavailable. For American Express, information is not available. For Maestro, the address is not checked or the acquirer had no response. The service is not available.</summary>
    public const string U = "U";

    /// <summary>For Visa, Mastercard, or Discover transactions, whole ZIP code. For American Express, the card holder name, address, and postal code are all incorrect.</summary>
    public const string W = "W";

    /// <summary>For Visa, Mastercard, or Discover transactions, exact match of the address and the nine-digit ZIP code. For American Express, the card holder name, address, and postal code are all incorrect.</summary>
    public const string X = "X";

    /// <summary>For Visa, Mastercard, or Discover transactions, the address and five-digit ZIP code match. For American Express, the card holder address and postal code are both correct.</summary>
    public const string Y = "Y";

    /// <summary>For Visa, Mastercard, or Discover transactions, the five-digit ZIP code matches but no address. For American Express, only the card holder postal code is correct.</summary>
    public const string Z = "Z";

    /// <summary>For Maestro, no AVS response was obtained.</summary>
    public const string Null = "Null";

    /// <summary>For Maestro, all address information matches.</summary>
    public const string _0 = "0";

    /// <summary>For Maestro, none of the address information matches.</summary>
    public const string _1 = "1";

    /// <summary>For Maestro, part of the address information matches.</summary>
    public const string _2 = "2";

    /// <summary>For Maestro, the merchant did not provide AVS information. It was not processed.</summary>
    public const string _3 = "3";

    /// <summary>For Maestro, the address was not checked or the acquirer had no response. The service is not available.</summary>
    public const string _4 = "4";
}
