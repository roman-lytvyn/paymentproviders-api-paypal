namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Operating System type of the device that the buyer is using.</summary>
public static class NativeAppContextOsType
{
    /// <summary>Google Android OS.</summary>
    public const string Android = "ANDROID";

    /// <summary>Apple OS typically found in Apple mobile devices.</summary>
    public const string Ios = "IOS";

    /// <summary>Any other OS type.</summary>
    public const string Other = "OTHER";
}
