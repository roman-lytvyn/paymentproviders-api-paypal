namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Constraint type defines whether given payment sources needs to be included or excluded.</summary>
public static class FindEligibleMethodsRequestPreferencesPaymentSourceConstraintConstraintType
{
    public const string Include = "INCLUDE";

    public const string Exclude = "EXCLUDE";
}
