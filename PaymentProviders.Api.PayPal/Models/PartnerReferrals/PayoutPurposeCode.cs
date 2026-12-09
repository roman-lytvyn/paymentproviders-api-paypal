namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The purpose code. Required only for India. For more information, see the Reserve Bank Of India web site. Value is: <c>P0104</c>. Cross border delivery of goods and services. <c>P0301</c>. Business related travel purchase. <c>P0801</c>. Hardware consulting. <c>P0802</c>. Software consulting. <c>P0803</c>. Data processing consulting. <c>P0805</c>. Freelance journalism. <c>P0806</c>. Other information services. <c>P0902</c>. Licensing revenues. <c>P1004</c>. Legal. <c>P1005</c>. Accounting and tax. <c>P1006</c>. Business and management consultancy. <c>P1007</c>. Advertising and market research. <c>P1008</c>. Research and development. <c>P1009</c>. Architectural services.</summary>
public static class PayoutPurposeCode
{
    /// <summary>Cross border delivery of goods and services.</summary>
    public const string P0104 = "P0104";

    /// <summary>Business related travel purchase.</summary>
    public const string P0301 = "P0301";

    /// <summary>Hardware consulting.</summary>
    public const string P0801 = "P0801";

    /// <summary>Software consulting.</summary>
    public const string P0802 = "P0802";

    /// <summary>Data processing consulting.</summary>
    public const string P0803 = "P0803";

    /// <summary>Freelance journalism.</summary>
    public const string P0805 = "P0805";

    /// <summary>Other information services.</summary>
    public const string P0806 = "P0806";

    /// <summary>Licensing revenues.</summary>
    public const string P0902 = "P0902";

    /// <summary>Legal.</summary>
    public const string P1004 = "P1004";

    /// <summary>Accounting and tax.</summary>
    public const string P1005 = "P1005";

    /// <summary>Business and management consultancy.</summary>
    public const string P1006 = "P1006";

    /// <summary>Advertising and market research.</summary>
    public const string P1007 = "P1007";

    /// <summary>Research and development.</summary>
    public const string P1008 = "P1008";

    /// <summary>Architectural services.</summary>
    public const string P1009 = "P1009";
}
