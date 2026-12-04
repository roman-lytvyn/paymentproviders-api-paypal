namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The field names in the template for discount, shipping, and custom amounts.</summary>
public static class TemplateSubtotalField
{
    /// <summary>The discount as a percent or amount at invoice level. The invoice discount amount is subtracted from the item total.</summary>
    public const string Discount = "DISCOUNT";

    /// <summary>The shipping fee for all items in the invoice template. Also includes the tax on shipping.</summary>
    public const string Shipping = "SHIPPING";

    /// <summary>The custom amount to apply to an invoice in the template. If you include a label, you must include the custom amount.</summary>
    public const string Custom = "CUSTOM";

    /// <summary>The tax on shipping fee for all items in the invoice template.</summary>
    public const string ShippingTax = "SHIPPING_TAX";
}
