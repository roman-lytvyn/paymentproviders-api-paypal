namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The customer's tax ID type.</summary>
public static class TaxInfoTaxIdType
{
    /// <summary>The individual tax ID type, typically is 11 characters long.</summary>
    public const string BrCpf = "BR_CPF";

    /// <summary>The business tax ID type, typically is 14 characters long.</summary>
    public const string BrCnpj = "BR_CNPJ";
}
