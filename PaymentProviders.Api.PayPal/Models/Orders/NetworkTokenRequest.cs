using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The Third Party Network token used to fund a payment.</summary>
public class NetworkTokenRequest
{
    /// <summary>Third party network token number.</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>The card expiration year and month, in Internet date format.</summary>
    [JsonProperty("expiry")]
    public string? Expiry { get; set; }

    /// <summary>An Encrypted one-time use value that's sent along with Network Token. This field is not required to be present for recurring transactions.</summary>
    [JsonProperty("cryptogram")]
    public string? Cryptogram { get; set; }

    /// <summary>Electronic Commerce Indicator (ECI). The ECI value is part of the 2 data elements that indicate the transaction was processed electronically. This should be passed on the authorization transaction to the Gateway/Processor.</summary>
    /// <seealso cref="EciFlag"/>
    [JsonProperty("eci_flag")]
    public string? EciFlag { get; set; }

    /// <summary>A TRID, or a Token Requestor ID, is an identifier used by merchants to request network tokens from card networks. A TRID is a precursor to obtaining a network token for a credit card primary account number (PAN), and will aid in enabling secure card on file (COF) payments and reducing fraud.</summary>
    [JsonProperty("token_requestor_id")]
    public string? TokenRequestorId { get; set; }
}
