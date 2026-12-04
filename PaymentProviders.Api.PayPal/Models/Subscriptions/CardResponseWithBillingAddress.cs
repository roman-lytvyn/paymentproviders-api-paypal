using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

public class CardResponseWithBillingAddress
{
    /// <summary>The card holder's name as it appears on the card.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The last digits of the payment card.</summary>
    [JsonProperty("last_digits")]
    public string? LastDigits { get; set; }

    /// <summary>The card brand or network. Typically used in the response.</summary>
    /// <seealso cref="CardResponseWithBillingAddressBrand"/>
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    /// <summary>Array of brands or networks associated with the card.</summary>
    /// <seealso cref="CardResponseWithBillingAddressAvailableNetworks"/>
    [JsonProperty("available_networks")]
    public List<string>? AvailableNetworks { get; set; }

    /// <summary>The payment card type.</summary>
    /// <seealso cref="CardType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Results of Authentication such as 3D Secure.</summary>
    [JsonProperty("authentication_result")]
    public AuthenticationResponse? AuthenticationResult { get; set; }

    /// <summary>Additional attributes associated with the use of this card.</summary>
    [JsonProperty("attributes")]
    public SubscriptionCardAttributesResponse? Attributes { get; set; }

    /// <summary>Representation of card details as received in the request.</summary>
    [JsonProperty("from_request")]
    public CardFromRequest? FromRequest { get; set; }

    /// <summary>The card expiration year and month, in Internet date format.</summary>
    [JsonProperty("expiry")]
    public string? Expiry { get; set; }

    /// <summary>Bank Identification Number (BIN) details used to fund a payment.</summary>
    [JsonProperty("bin_details")]
    public BinDetails? BinDetails { get; set; }

    /// <summary>Provides additional details to process a payment using a <c>card</c> that has been stored or is intended to be stored (also referred to as stored_credential or card-on-file). Parameter compatibility: <c>payment_type=ONE_TIME</c> is compatible only with <c>payment_initiator=CUSTOMER</c>. <c>usage=FIRST</c> is compatible only with <c>payment_initiator=CUSTOMER</c>. <c>previous_transaction_reference</c> or <c>previous_network_transaction_reference</c> is compatible only with <c>payment_initiator=MERCHANT</c>. Only one of the parameters - <c>previous_transaction_reference</c> and <c>previous_network_transaction_reference</c> - can be present in the request.</summary>
    [JsonProperty("stored_credential")]
    public SubscriptionCardStoredCredential? StoredCredential { get; set; }

    /// <summary>The portable international postal address. Maps to AddressValidationMetadata and HTML 5.1 Autofilling form controls: the autocomplete attribute.</summary>
    [JsonProperty("billing_address")]
    public CardResponseWithBillingAddressBillingAddress? BillingAddress { get; set; }

    /// <summary>Currency code of the given instrument</summary>
    [JsonProperty("currency_code")]
    public string? CurrencyCode { get; set; }
}
