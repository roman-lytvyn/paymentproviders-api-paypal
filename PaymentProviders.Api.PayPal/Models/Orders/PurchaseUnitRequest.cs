using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The purchase unit request. Includes required information for the payment contract.</summary>
public class PurchaseUnitRequest
{
    /// <summary>The API caller-provided external ID for the purchase unit. Required for multiple purchase units when you must update the order through <c>PATCH</c>. If you omit this value and the order contains only one purchase unit, PayPal sets this value to <c>default</c>.</summary>
    [JsonProperty("reference_id")]
    public string? ReferenceId { get; set; }

    /// <summary>The total order amount with an optional breakdown that provides details, such as the total item amount, total tax amount, shipping, handling, insurance, and discounts, if any. If you specify <c>amount.breakdown</c>, the amount equals <c>item_total</c> plus <c>tax_total</c> plus <c>shipping</c> plus <c>handling</c> plus <c>insurance</c> minus <c>shipping_discount</c> minus discount. The amount must be a positive number. The <c>amount.value</c> field supports up to 15 digits preceding the decimal. For a list of supported currencies, decimal precision, and maximum charge amount, see the PayPal REST APIs Currency Codes.</summary>
    [JsonProperty("amount")]
    public AmountWithBreakdown? Amount { get; set; }

    /// <summary>The merchant who receives payment for this transaction.</summary>
    [JsonProperty("payee")]
    public PayeeBase? Payee { get; set; }

    /// <summary>Any additional payment instructions to be consider during payment processing. This processing instruction is applicable for Capturing an order or Authorizing an Order.</summary>
    [JsonProperty("payment_instruction")]
    public PaymentInstruction? PaymentInstruction { get; set; }

    /// <summary>This field supports up to 3,000 characters, but any content beyond 127 characters (including spaces) will be truncated. The 127 character limit is reflected in the response representation of this field. The purchase description. The maximum length of the character is dependent on the type of characters used. The character length is specified assuming a US ASCII character. Depending on type of character; (e.g. accented character, Japanese characters) the number of characters that that can be specified as input might not equal the permissible max length.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The API caller-provided external ID. Used to reconcile client transactions with PayPal transactions. Appears in transaction and settlement reports but is not visible to the payer.</summary>
    [JsonProperty("custom_id")]
    public string? CustomId { get; set; }

    /// <summary>The API caller-provided external invoice number for this order. Appears in both the payer's transaction history and the emails that the payer receives. invoice_id values are required to be unique within each merchant account by default. Although the uniqueness validation is configurable, disabling this behavior will remove the account's ability to use invoice_id in other APIs as an identifier. It is highly recommended to keep a unique invoice_id for each Order.</summary>
    [JsonProperty("invoice_id")]
    public string? InvoiceId { get; set; }

    /// <summary>This field supports up to 127 characters, but any content beyond 22 characters (including spaces) will be truncated. The 22 character limit is reflected in the response representation of this field. The soft descriptor is the dynamic text used to construct the statement descriptor that appears on a payer's card statement. If an Order is paid using the "PayPal Wallet", the statement descriptor will appear in following format on the payer's card statement: <c>PAYPAL_prefix+(space)+merchant_descriptor+(space)+ soft_descriptor</c> Note: The merchant descriptor is the descriptor of the merchant’s payment receiving preferences which can be seen by logging into the merchant account https://www.sandbox.paypal.com/businessprofile/settings/info/edit The <c>PAYPAL</c> prefix uses 8 characters. Only the first 22 characters will be displayed in the statement. For example, if: The PayPal prefix toggle is <c>PAYPAL *</c>. The merchant descriptor in the profile is <c>Janes Gift</c>. The soft descriptor is <c>800-123-1234</c>. Then, the statement descriptor on the card is <c>PAYPAL * Janes Gift 80</c>.</summary>
    [JsonProperty("soft_descriptor")]
    public string? SoftDescriptor { get; set; }

    /// <summary>An array of items that the customer purchases from the merchant.</summary>
    [JsonProperty("items")]
    public List<ItemRequest>? Items { get; set; }

    /// <summary>The name and address of the person to whom to ship the items.</summary>
    [JsonProperty("shipping")]
    public ShippingDetail? Shipping { get; set; }

    /// <summary>Contains Supplementary Data.</summary>
    [JsonProperty("supplementary_data")]
    public SupplementaryData? SupplementaryData { get; set; }
}
