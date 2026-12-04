using System.Collections.Generic;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Optional query parameters of <c>Reports.SearchTransactionsAsync</c>.</summary>
public class ReportsSearchTransactionsOptions
{
    /// <summary>Filters the transactions in the response by a PayPal transaction ID. A valid transaction ID is 17 characters long, except for an order ID, which is 19 characters long. Note: A transaction ID is not unique in the reporting system. The response can list two transactions with the same ID. One transaction can be balance affecting while the other is non-balance affecting.</summary>
    public string? TransactionId { get; set; }

    /// <summary>Filters the transactions in the response by a PayPal transaction event code. See Transaction event codes.</summary>
    public string? TransactionType { get; set; }

    /// <summary>Filters the transactions in the response by a PayPal transaction status code. Value is: Status&amp;nbsp;code Description <c>D</c> PayPal or merchant rules denied the transaction. <c>P</c> The transaction is pending. The transaction was created but waits for another payment process to complete, such as an ACH transaction, before the status changes to <c>S</c>. <c>S</c> The transaction successfully completed without a denial and after any pending statuses. <c>V</c> A successful transaction was reversed and funds were refunded to the original sender.</summary>
    public string? TransactionStatus { get; set; }

    /// <summary>Filters the transactions in the response by a gross transaction amount range. Specify the range as <c> TO </c>, where <c></c> is the lower limit of the gross PayPal transaction amount and <c></c> is the upper limit of the gross transaction amount. Specify the amounts in lower denominations. For example, to search for transactions from $5.00 to $10.05, specify <c>[500 TO 1005]</c>. Note:The values must be URL encoded.</summary>
    public string? TransactionAmount { get; set; }

    /// <summary>Filters the transactions in the response by a three-character ISO-4217 currency code for the PayPal transaction currency.</summary>
    public string? TransactionCurrency { get; set; }

    /// <summary>Filters the transactions in the response by a payment instrument type. Value is either: <c>CREDITCARD</c>. Returns a direct credit card transaction with a corresponding value. <c>DEBITCARD</c>. Returns a debit card transaction with a corresponding value. If you omit this parameter, the API does not apply this filter.</summary>
    public string? PaymentInstrumentType { get; set; }

    /// <summary>Filters the transactions in the response by a store ID.</summary>
    public string? StoreId { get; set; }

    /// <summary>Filters the transactions in the response by a terminal ID.</summary>
    public string? TerminalId { get; set; }

    /// <summary>Indicates which fields appear in the response. Value is a single field or a comma-separated list of fields. The <c>transaction_info</c> value returns only the transaction details in the response. To include all fields in the response, specify <c>fields=all</c>. Valid fields are: <c>transaction_info</c>. The transaction information. Includes the ID of the PayPal account of the payee, the PayPal-generated transaction ID, the PayPal-generated base ID, the PayPal reference ID type, the transaction event code, the date and time when the transaction was initiated and was last updated, the transaction amounts including the PayPal fee, any discounts, insurance, the transaction status, and other information about the transaction. <c>payer_info</c>. The payer information. Includes the PayPal customer account ID and the payer's email address, primary phone number, name, country code, address, and whether the payer is verified or unverified. <c>shipping_info</c>. The shipping information. Includes the recipient's name, the shipping method for this order, the shipping address for this order, and the secondary address associated with this order. <c>auction_info</c>. The auction information. Includes the name of the auction site, the auction site URL, the ID of the customer who makes the purchase in the auction, and the date and time when the auction closes. <c>cart_info</c>. The cart information. Includes an array of item details, whether the item amount or the shipping amount already includes tax, and the ID of the invoice for PayPal-generated invoices. <c>incentive_info</c>. An array of incentive detail objects. Each object includes the incentive, such as a special offer or coupon, the incentive amount, and the incentive program code that identifies a merchant loyalty or incentive program. <c>store_info</c>. The store information. Includes the ID of the merchant store and the terminal ID for the checkout stand in the merchant store.</summary>
    public string? Fields { get; set; }

    /// <summary>Indicates whether the response includes only balance-impacting transactions or all transactions. Value is either: <c>Y</c>. The default. The response includes only balance transactions. <c>N</c>. The response includes all transactions.</summary>
    public string? BalanceAffectingRecordsOnly { get; set; }

    /// <summary>The number of items to return in the response. So, the combination of <c>page=1</c> and <c>page_size=20</c> returns the first 20 items. The combination of <c>page=2</c> and <c>page_size=20</c> returns the next 20 items.</summary>
    public int? PageSize { get; set; }

    /// <summary>The zero-relative start index of the entire list of items that are returned in the response. So, the combination of <c>page=1</c> and <c>page_size=20</c> returns the first 20 items.</summary>
    public int? Page { get; set; }

    internal IDictionary<string, string> ToQuery() =>
        PayPalQuery.From(null)
            .Add("transaction_id", TransactionId)
            .Add("transaction_type", TransactionType)
            .Add("transaction_status", TransactionStatus)
            .Add("transaction_amount", TransactionAmount)
            .Add("transaction_currency", TransactionCurrency)
            .Add("payment_instrument_type", PaymentInstrumentType)
            .Add("store_id", StoreId)
            .Add("terminal_id", TerminalId)
            .Add("fields", Fields)
            .Add("balance_affecting_records_only", BalanceAffectingRecordsOnly)
            .Add("page_size", PageSize)
            .Add("page", Page)
            .Values;
}
