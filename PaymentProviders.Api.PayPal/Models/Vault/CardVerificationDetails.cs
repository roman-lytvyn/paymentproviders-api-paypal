using System;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Card Verification details including the authorization details and 3D SECURE details.</summary>
public class CardVerificationDetails
{
    /// <summary>DEPRECATED. This field is DEPRECATED. Please find the network transaction id data in the 'id' field under the 'network_transaction_reference' object instead of the 'verification' object.</summary>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("network_transaction_id")]
    public string? NetworkTransactionId { get; set; }

    /// <summary>DEPRECATED. This field is DEPRECATED. Please find the date data in the 'date' field under the 'network_transaction_reference' object instead of the 'verification' object.</summary>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("date")]
    public string? Date { get; set; }

    /// <summary>DEPRECATED. This field is DEPRECATED. Please find the network data in the 'network' field under the 'network_transaction_reference' object instead of the 'verification' object.</summary>
    /// <seealso cref="CardVerificationDetailsNetwork"/>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("network")]
    public string? Network { get; set; }

    /// <summary>DEPRECATED. This field is DEPRECATED. Please find the time data in the 'time' field under the 'network_transaction_reference' object instead of the 'verification' object.</summary>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("time")]
    public string? Time { get; set; }

    /// <summary>The amount used for card verification.</summary>
    [JsonProperty("amount")]
    public Money? Amount { get; set; }

    /// <summary>The processor response information for payment requests, such as direct credit card transactions.</summary>
    [JsonProperty("processor_response")]
    public CardVerificationDetailsProcessorResponse? ProcessorResponse { get; set; }

    /// <summary>DEPRECATED. This field is DEPRECATED. Please find the 3D secure authentication data in the 'three_d_secure' object under the 'authentication_result' object instead of the 'verification' object.</summary>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("three_d_secure")]
    public object? ThreeDSecure { get; set; }
}
