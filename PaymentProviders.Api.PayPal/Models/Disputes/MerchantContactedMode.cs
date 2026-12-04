namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The method used to contact the merchant.</summary>
public static class MerchantContactedMode
{
    /// <summary>The merchant was contacted through his website.</summary>
    public const string Website = "WEBSITE";

    /// <summary>The merchant was contacted through either phone or fax.</summary>
    public const string Phone = "PHONE";

    /// <summary>The merchant was contacted through either email or text message.</summary>
    public const string Email = "EMAIL";

    /// <summary>The merchant was contacted through a written communication.</summary>
    public const string Written = "WRITTEN";

    /// <summary>The merchant was contacted in person.</summary>
    public const string InPerson = "IN_PERSON";
}
