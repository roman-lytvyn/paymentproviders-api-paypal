namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The dispute source through which customer initiated the dispute.</summary>
public static class DisputeSource
{
    /// <summary>The dispute is initiated through a email communication.</summary>
    public const string Email = "EMAIL";

    /// <summary>The dispute is filed directly on paypal website.</summary>
    public const string Web = "WEB";

    /// <summary>The dispute is initiated through a chat communication.</summary>
    public const string Chat = "CHAT";

    /// <summary>The dispute is initiated through automated phone system.</summary>
    public const string Ivr = "IVR";

    /// <summary>The dispute is initiated through a phone call from user.</summary>
    public const string Phone = "PHONE";

    /// <summary>The dispute is filed directly on paypal application on mobile.</summary>
    public const string MobileApp = "MOBILE_APP";

    /// <summary>The dispute is filed directly on paypal mobile web page.</summary>
    public const string MobileWeb = "MOBILE_WEB";

    /// <summary>The dispute is filed directly through API request.</summary>
    public const string Api = "API";
}
