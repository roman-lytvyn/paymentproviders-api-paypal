using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Information needed to pay using ApplePay.</summary>
public class ApplePay
{
    /// <summary>ApplePay transaction identifier, this will be the unique identifier for this transaction provided by Apple. The pattern is defined by an external party and supports Unicode.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Encrypted ApplePay token, containing card information. This token would be base64encoded. The pattern is defined by an external party and supports Unicode.</summary>
    [JsonProperty("token")]
    public string? Token { get; set; }

    /// <summary>Name on the wallet.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The email address of the account holder associated with this payment method.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>The phone number, in its canonical international E.164 numbering plan format. Supports only the <c>national_number</c> property.</summary>
    [JsonProperty("phone_number")]
    public Phone? PhoneNumber { get; set; }

    /// <summary>The payment card information.</summary>
    [JsonProperty("card")]
    public ApplePayCardResponse? Card { get; set; }

    /// <summary>Additional attributes associated with apple pay.</summary>
    [JsonProperty("attributes")]
    public ApplePayAttributesResponse? Attributes { get; set; }

    /// <summary>Provides additional details to process a payment using a <c>card</c> that has been stored or is intended to be stored (also referred to as stored_credential or card-on-file). Parameter compatibility: <c>payment_type=ONE_TIME</c> is compatible only with <c>payment_initiator=CUSTOMER</c>. <c>usage=FIRST</c> is compatible only with <c>payment_initiator=CUSTOMER</c>. <c>previous_transaction_reference</c> or <c>previous_network_transaction_reference</c> is compatible only with <c>payment_initiator=MERCHANT</c>. Only one of the parameters - <c>previous_transaction_reference</c> and <c>previous_network_transaction_reference</c> - can be present in the request.</summary>
    [JsonProperty("stored_credential")]
    public CardStoredCredential? StoredCredential { get; set; }
}
