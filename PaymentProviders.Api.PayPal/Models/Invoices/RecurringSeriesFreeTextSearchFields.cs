namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Supported recurring invoices series free text search fields.</summary>
public static class RecurringSeriesFreeTextSearchFields
{
    /// <summary>Notes associated with the recurring invoices series.</summary>
    public const string Notes = "NOTES";

    /// <summary>Merchant memo related to the recurring invoices series.</summary>
    public const string MerchantMemo = "MERCHANT_MEMO";

    /// <summary>Payer's reference information.</summary>
    public const string PayerReferenceInfo = "PAYER_REFERENCE_INFO";

    /// <summary>Email address associated with billing.</summary>
    public const string BillingEmail = "BILLING_EMAIL";

    /// <summary>Name associated with billing.</summary>
    public const string BillingName = "BILLING_NAME";

    /// <summary>Business name associated with billing.</summary>
    public const string BillingBusinessName = "BILLING_BUSINESS_NAME";

    /// <summary>Phone number associated with billing.</summary>
    public const string BillingPhoneNumber = "BILLING_PHONE_NUMBER";

    /// <summary>Name associated with shipping.</summary>
    public const string ShippingName = "SHIPPING_NAME";

    /// <summary>Business name associated with shipping.</summary>
    public const string ShippingBusinessName = "SHIPPING_BUSINESS_NAME";

    /// <summary>Phone number associated with shipping.</summary>
    public const string ShippingPhoneNumber = "SHIPPING_PHONE_NUMBER";

    /// <summary>Name of the recurring invoices series item.</summary>
    public const string ItemName = "ITEM_NAME";

    /// <summary>Tax name associated with the recurring invoices series item.</summary>
    public const string ItemTaxName = "ITEM_TAX_NAME";

    /// <summary>Discount name associated with the recurring invoices series item.</summary>
    public const string ItemDiscountName = "ITEM_DISCOUNT_NAME";

    /// <summary>Discount name associated with the recurring invoices series.</summary>
    public const string InvoiceDiscountName = "INVOICE_DISCOUNT_NAME";

    /// <summary>Search in all available search fields.</summary>
    public const string All = "ALL";
}
