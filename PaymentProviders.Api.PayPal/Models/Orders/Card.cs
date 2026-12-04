using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payment card to use to fund a payment. Can be a credit or debit card.</summary>
public class Card
{
    /// <summary>The PayPal-generated ID for the card.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The card holder's name as it appears on the card.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The primary account number (PAN) for the payment card.</summary>
    [JsonProperty("number")]
    public string? Number { get; set; }

    /// <summary>The card expiration year and month, in Internet date format For example: 2028-04</summary>
    [JsonProperty("expiry")]
    public string? Expiry { get; set; }

    /// <summary>The three- or four-digit security code of the card. Also known as the CVV, CVC, CVN, CVE, or CID. This parameter cannot be present in the request when <c>payment_initiator=MERCHANT</c>.</summary>
    [JsonProperty("security_code")]
    public string? SecurityCode { get; set; }

    /// <summary>The last digits of the payment card.</summary>
    [JsonProperty("last_digits")]
    public string? LastDigits { get; set; }

    /// <summary>The card brand or network. Typically used in the response. DEPRECATED See type</summary>
    /// <seealso cref="CardCardType"/>
    [JsonProperty("card_type")]
    public string? CardType { get; set; }

    /// <summary>The payment card type.</summary>
    /// <seealso cref="CardType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The card brand or network. Typically used in the response.</summary>
    /// <seealso cref="CardBrand"/>
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    /// <summary>The billing address for this card. Supports only the <c>address_line_1</c>, <c>address_line_2</c>, <c>admin_area_1</c>, <c>admin_area_2</c>, <c>postal_code</c>, and <c>country_code</c> properties.</summary>
    [JsonProperty("billing_address")]
    public AddressPortable? BillingAddress { get; set; }

    /// <summary>Additional attributes associated with the use of this card.</summary>
    [JsonProperty("attributes")]
    public CardAttributes? Attributes { get; set; }
}
