using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The authorized payment transaction.</summary>
public class Authorization
{
    /// <summary>The status for the authorized payment.</summary>
    /// <seealso cref="AuthorizationStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The details of the authorized order pending status.</summary>
    [JsonProperty("status_details")]
    public AuthorizationStatusDetails? StatusDetails { get; set; }

    /// <summary>The PayPal-generated ID for the authorized payment.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The amount for this authorized payment.</summary>
    [JsonProperty("amount")]
    public AmountWithBreakdown? Amount { get; set; }

    /// <summary>The API caller-provided external invoice number for this order. Appears in both the payer's transaction history and the emails that the payer receives.</summary>
    [JsonProperty("invoice_id")]
    public string? InvoiceId { get; set; }

    /// <summary>The API caller-provided external ID. Used to reconcile API caller-initiated transactions with PayPal transactions. Appears in transaction and settlement reports.</summary>
    [JsonProperty("custom_id")]
    public string? CustomId { get; set; }

    /// <summary>Reference values used by the card network to identify a transaction.</summary>
    [JsonProperty("network_transaction_reference")]
    public NetworkTransaction? NetworkTransactionReference { get; set; }

    /// <summary>The level of protection offered as defined by PayPal Seller Protection for Merchants.</summary>
    [JsonProperty("seller_protection")]
    public SellerProtection? SellerProtection { get; set; }

    /// <summary>The date and time when the authorized payment expires, in Internet date and time format.</summary>
    [JsonProperty("expiration_time")]
    public string? ExpirationTime { get; set; }

    /// <summary>An array of related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }

    /// <summary>The date and time when the transaction occurred, in Internet date and time format.</summary>
    [JsonProperty("create_time")]
    public string? CreateTime { get; set; }

    /// <summary>The date and time when the transaction was last updated, in Internet date and time format.</summary>
    [JsonProperty("update_time")]
    public string? UpdateTime { get; set; }

    /// <summary>The supplementary data.</summary>
    [JsonProperty("supplementary_data")]
    public PaymentSupplementaryData? SupplementaryData { get; set; }

    /// <summary>The details for the merchant who receives the funds and fulfills the order. The merchant is also known as the payee.</summary>
    [JsonProperty("payee")]
    public PayeeBase? Payee { get; set; }
}
