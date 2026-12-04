using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

public class NetworkTransactionReferenceEntity
{
    /// <summary>Transaction reference id returned by the scheme. For Visa and Amex, this is the "Tran id" field in response. For MasterCard, this is the "BankNet reference id" field in response. For Discover, this is the "NRID" field in response. The pattern we expect for this field from Visa/Amex/CB/Discover is numeric, Mastercard/BNPP is alphanumeric and Paysecure is alphanumeric with special character -.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The date that the transaction was authorized by the scheme. This field may not be returned for all networks. MasterCard refers to this field as "BankNet reference date.</summary>
    [JsonProperty("date")]
    public string? Date { get; set; }

    /// <summary>Name of the card network through which the transaction was routed.</summary>
    /// <seealso cref="NetworkTransactionReferenceEntityNetwork"/>
    [JsonProperty("network")]
    public string? Network { get; set; }

    /// <summary>Reference ID issued for the card transaction. This ID can be used to track the transaction across processors, card brands and issuing banks.</summary>
    [JsonProperty("acquirer_reference_number")]
    public string? AcquirerReferenceNumber { get; set; }

    /// <summary>The date and time when the instrument was verified.</summary>
    [JsonProperty("time")]
    public string? Time { get; set; }
}
