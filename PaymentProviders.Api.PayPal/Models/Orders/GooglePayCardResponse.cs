using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payment card to use to fund a Google Pay payment response. Can be a credit or debit card.</summary>
public class GooglePayCardResponse
{
    /// <summary>The card holder's name as it appears on the card.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The last digits of the payment card.</summary>
    [JsonProperty("last_digits")]
    public string? LastDigits { get; set; }

    /// <summary>The payment card type.</summary>
    /// <seealso cref="CardType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The card brand or network. Typically used in the response.</summary>
    /// <seealso cref="GooglePayCardResponseBrand"/>
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    /// <summary>The billing address for this card. Supports only the <c>address_line_1</c>, <c>address_line_2</c>, <c>admin_area_1</c>, <c>admin_area_2</c>, <c>postal_code</c>, and <c>country_code</c> properties.</summary>
    [JsonProperty("billing_address")]
    public AddressPortable? BillingAddress { get; set; }

    /// <summary>Results of Authentication such as 3D Secure.</summary>
    [JsonProperty("authentication_result")]
    public AuthenticationResponse? AuthenticationResult { get; set; }
}
