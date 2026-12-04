namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The field names for the invoice line items in the template.</summary>
public static class TemplateItemField
{
    /// <summary>The quantity of the item in the template that the invoicer provides to the payer. Value is from <c>-1000000</c> to <c>1000000</c>. Supports up to five decimal places.</summary>
    public const string ItemsQuantity = "ITEMS_QUANTITY";

    /// <summary>The description of the item in the invoice template.</summary>
    public const string ItemsDescription = "ITEMS_DESCRIPTION";

    /// <summary>The date in invoice template when the item or service was provided, in Internet date and time format. For example, *yyyy*-*MM*-*dd*T*z*.</summary>
    public const string ItemsDate = "ITEMS_DATE";

    /// <summary>The item discount in the invoice template. Discount as a percent or amount at invoice level. Invoice discount amount is subtracted from the item total.</summary>
    public const string ItemsDiscount = "ITEMS_DISCOUNT";

    /// <summary>The tax associated with the item in the invoice template. The tax amount is added to the item total. Value is from <c>0</c> to <c>100</c>. Supports up to five decimal places.</summary>
    public const string ItemsTax = "ITEMS_TAX";
}
