using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The purchase unit details. Used to capture required information for the payment contract.</summary>
public class PurchaseUnit
{
    /// <summary>The API caller-provided external ID for the purchase unit. Required for multiple purchase units when you must update the order through <c>PATCH</c>. If you omit this value and the order contains only one purchase unit, PayPal sets this value to <c>default</c>. Note: If there are multiple purchase units, <c>reference_id</c> is required for each purchase unit.</summary>
    [JsonProperty("reference_id")]
    public string? ReferenceId { get; set; }

    /// <summary>The total order amount with an optional breakdown that provides details, such as the total item amount, total tax amount, shipping, handling, insurance, and discounts, if any. If you specify <c>amount.breakdown</c>, the amount equals <c>item_total</c> plus <c>tax_total</c> plus <c>shipping</c> plus <c>handling</c> plus <c>insurance</c> minus <c>shipping_discount</c> minus discount. The amount must be a positive number. For listed of supported currencies and decimal precision, see the PayPal REST APIs Currency Codes.</summary>
    [JsonProperty("amount")]
    public AmountWithBreakdown? Amount { get; set; }

    /// <summary>The merchant who receives payment for this transaction.</summary>
    [JsonProperty("payee")]
    public PayeeBase? Payee { get; set; }

    /// <summary>Any additional payment instructions to be consider during payment processing. This processing instruction is applicable for Capturing an order or Authorizing an Order.</summary>
    [JsonProperty("payment_instruction")]
    public PaymentInstruction? PaymentInstruction { get; set; }

    /// <summary>The purchase description.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The API caller-provided external ID. Used to reconcile API caller-initiated transactions with PayPal transactions. Appears in transaction and settlement reports.</summary>
    [JsonProperty("custom_id")]
    public string? CustomId { get; set; }

    /// <summary>The API caller-provided external invoice ID for this order.</summary>
    [JsonProperty("invoice_id")]
    public string? InvoiceId { get; set; }

    /// <summary>The PayPal-generated ID for the purchase unit. This ID appears in both the payer's transaction history and the emails that the payer receives. In addition, this ID is available in transaction and settlement reports that merchants and API callers can use to reconcile transactions. This ID is only available when an order is saved by calling <c>v2/checkout/orders/id/save</c>.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The payment descriptor on account transactions on the customer's credit card statement, that PayPal sends to processors. The maximum length of the soft descriptor information that you can pass in the API field is 22 characters, in the following format:<c>22 - len(PAYPAL * (8)) - len(Descriptor in Payment Receiving Preferences of Merchant account + 1)</c>The PAYPAL prefix uses 8 characters. The soft descriptor supports the following ASCII characters: Alphanumeric characters Dashes Asterisks Periods (.) Spaces For Wallet payments marketplace integrations: The merchant descriptor in the Payment Receiving Preferences must be the marketplace name. You can't use the remaining space to show the customer service number. The remaining spaces can be a combination of seller name and country. For unbranded payments (Direct Card) marketplace integrations, use a combination of the seller name and phone number.</summary>
    [JsonProperty("soft_descriptor")]
    public string? SoftDescriptor { get; set; }

    /// <summary>An array of items that the customer purchases from the merchant.</summary>
    [JsonProperty("items")]
    public List<Item>? Items { get; set; }

    /// <summary>The shipping address and method.</summary>
    [JsonProperty("shipping")]
    public ShippingWithTrackingDetails? Shipping { get; set; }

    /// <summary>Supplementary data about this payment. Merchants and partners can add Level 2 and 3 data to payments to reduce risk and payment processing costs. For more information about processing payments, see checkout or multiparty checkout.</summary>
    [JsonProperty("supplementary_data")]
    public SupplementaryData? SupplementaryData { get; set; }

    /// <summary>The comprehensive history of payments for the purchase unit.</summary>
    [JsonProperty("payments")]
    public PaymentCollection? Payments { get; set; }

    /// <summary>The error reason code and description that are the reason for the most recent order decline.</summary>
    [JsonProperty("most_recent_errors")]
    public List<Dictionary<string, dynamic>>? MostRecentErrors { get; set; }
}
