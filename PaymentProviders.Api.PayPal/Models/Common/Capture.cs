using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A captured payment.</summary>
public class Capture
{
    /// <summary>The status of the captured payment.</summary>
    /// <seealso cref="CaptureStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The details of the captured payment status.</summary>
    [JsonProperty("status_details")]
    public CaptureStatusDetails? StatusDetails { get; set; }

    /// <summary>The PayPal-generated ID for the captured payment.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The amount for this captured payment.</summary>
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

    /// <summary>Indicates whether you can make additional captures against the authorized payment. Set to <c>true</c> if you do not intend to capture additional payments against the authorization. Set to <c>false</c> if you intend to capture additional payments against the authorization.</summary>
    [JsonProperty("final_capture")]
    public bool? FinalCapture { get; set; }

    /// <summary>The detailed breakdown of the capture activity. This is not available for transactions that are in pending state.</summary>
    [JsonProperty("seller_receivable_breakdown")]
    public SellerReceivableBreakdown? SellerReceivableBreakdown { get; set; }

    /// <summary>The funds that are held on behalf of the merchant.</summary>
    /// <seealso cref="DisbursementMode"/>
    [JsonProperty("disbursement_mode")]
    public string? DisbursementMode { get; set; }

    /// <summary>An array of related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }

    /// <summary>An object that provides additional processor information for a direct credit card transaction.</summary>
    [JsonProperty("processor_response")]
    public ProcessorResponse? ProcessorResponse { get; set; }

    /// <summary>The date and time when the transaction occurred, in Internet date and time format.</summary>
    [JsonProperty("create_time")]
    public string? CreateTime { get; set; }

    /// <summary>The date and time when the transaction was last updated, in Internet date and time format.</summary>
    [JsonProperty("update_time")]
    public string? UpdateTime { get; set; }

    /// <summary>An object that provides supplementary/additional data related to a payment transaction.</summary>
    [JsonProperty("supplementary_data")]
    public PaymentSupplementaryData? SupplementaryData { get; set; }

    /// <summary>The details for the merchant who receives the funds and fulfills the order. The merchant is also known as the payee.</summary>
    [JsonProperty("payee")]
    public PayeeBase? Payee { get; set; }
}
