namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The bank account ID type.</summary>
public static class IdentifierType
{
    /// <summary>The bank code.</summary>
    public const string BankCode = "BANK_CODE";

    /// <summary>The BI code.</summary>
    public const string BiCode = "BI_CODE";

    /// <summary>Branch code.</summary>
    public const string BranchCode = "BRANCH_CODE";

    /// <summary>The bank routing number.</summary>
    public const string RoutingNumber1 = "ROUTING_NUMBER_1";

    /// <summary>The bank routing number.</summary>
    public const string RoutingNumber2 = "ROUTING_NUMBER_2";

    /// <summary>The bank routing number.</summary>
    public const string RoutingNumber3 = "ROUTING_NUMBER_3";

    /// <summary>The bank swift code.</summary>
    public const string SwiftCode = "SWIFT_CODE";

    /// <summary>Swift code.</summary>
    public const string IntermediarySwiftCode = "INTERMEDIARY_SWIFT_CODE";

    /// <summary>BBAN.</summary>
    public const string Bban = "BBAN";

    /// <summary>BBAN enrypted.</summary>
    public const string BbanEncrypted = "BBAN_ENCRYPTED";

    /// <summary>BBAN HMAC.</summary>
    public const string BbanHmac = "BBAN_HMAC";

    /// <summary>Aggregator Yodlee.</summary>
    public const string AggregatorYodlee = "AGGREGATOR_YODLEE";
}
