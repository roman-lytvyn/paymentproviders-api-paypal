namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The field names for the invoice details in the template.</summary>
public static class TemplateDetailsSettingsField
{
    /// <summary>Order details information in the invoice template.</summary>
    public const string OrderDetails = "ORDER_DETAILS";

    /// <summary>Project details information in the invoice template.</summary>
    public const string ProjectDetails = "PROJECT_DETAILS";

    /// <summary>Service details information in the invoice template.</summary>
    public const string ServiceDetails = "SERVICE_DETAILS";
}
