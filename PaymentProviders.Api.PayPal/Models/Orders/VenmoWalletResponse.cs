using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Venmo wallet response.</summary>
public class VenmoWalletResponse
{
    /// <summary>The email address of the payer.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>This is an immutable system-generated id for a user's Venmo account.</summary>
    [JsonProperty("account_id")]
    public string? AccountId { get; set; }

    /// <summary>The Venmo user name chosen by the user, also know as a Venmo handle.</summary>
    [JsonProperty("user_name")]
    public string? UserName { get; set; }

    /// <summary>The name associated with the Venmo account. Supports only the <c>given_name</c> and <c>surname</c> properties.</summary>
    [JsonProperty("name")]
    public PayPalName? Name { get; set; }

    /// <summary>The phone number associated with the Venmo account, in its canonical international E.164 numbering plan format. Supports only the <c>national_number</c> property.</summary>
    [JsonProperty("phone_number")]
    public Phone? PhoneNumber { get; set; }

    /// <summary>The address of the payer. Supports only the <c>address_line_1</c>, <c>address_line_2</c>, <c>admin_area_1</c>, <c>admin_area_2</c>, <c>postal_code</c>, and <c>country_code</c> properties. Also referred to as the billing address of the customer.</summary>
    [JsonProperty("address")]
    public AddressPortable? Address { get; set; }

    /// <summary>Merchant preference on how the buyer can navigate back to merchant website post approving the transaction on the Venmo App.</summary>
    /// <seealso cref="VenmoWalletResponseReturnFlow"/>
    [JsonProperty("return_flow")]
    public string? ReturnFlow { get; set; }

    /// <summary>Additional attributes associated with the use of a Venmo Wallet.</summary>
    [JsonProperty("attributes")]
    public VenmoWalletAttributesResponse? Attributes { get; set; }
}
