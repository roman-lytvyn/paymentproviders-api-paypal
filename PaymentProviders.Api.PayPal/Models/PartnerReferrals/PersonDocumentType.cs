namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The type of documents.</summary>
public static class PersonDocumentType
{
    /// <summary>A social security number.</summary>
    public const string SocialSecurityNumber = "SOCIAL_SECURITY_NUMBER";

    /// <summary>The employee identification number.</summary>
    public const string EmploymentIdentificationNumber = "EMPLOYMENT_IDENTIFICATION_NUMBER";

    /// <summary>A tax identification number.</summary>
    public const string TaxIdentificationNumber = "TAX_IDENTIFICATION_NUMBER";

    /// <summary>The passport number.</summary>
    public const string PassportNumber = "PASSPORT_NUMBER";

    /// <summary>A pension fund ID.</summary>
    public const string PensionFundId = "PENSION_FUND_ID";

    /// <summary>The medical insurance ID.</summary>
    public const string MedicalInsuranceId = "MEDICAL_INSURANCE_ID";

    /// <summary>The identification number issued to Brazilian companies by the Department of Federal Revenue of Brazil.</summary>
    public const string Cnpj = "CNPJ";

    /// <summary>A Brazilian individual's taxpayer registry identification number.</summary>
    public const string Cpf = "CPF";

    /// <summary>The permanent account number issued by the Indian Income Tax Department.</summary>
    public const string Pan = "PAN";

    /// <summary>A National ID card number.</summary>
    public const string NationalIdCard = "NATIONAL_ID_CARD";
}
