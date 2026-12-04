using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The PayPal Wallet response.</summary>
public class PaypalWalletResponse
{
    /// <summary>The email address of the PayPal account holder.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>The PayPal-assigned ID for the PayPal account holder.</summary>
    [JsonProperty("account_id")]
    public string? AccountId { get; set; }

    /// <summary>The account status indicates whether the buyer has verified the financial details associated with their PayPal account.</summary>
    /// <seealso cref="PaypalWalletResponseAccountStatus"/>
    [JsonProperty("account_status")]
    public string? AccountStatus { get; set; }

    /// <summary>The name of the PayPal account holder. Supports only the <c>given_name</c> and <c>surname</c> properties.</summary>
    [JsonProperty("name")]
    public PayPalName? Name { get; set; }

    /// <summary>The phone type.</summary>
    /// <seealso cref="PhoneType"/>
    [JsonProperty("phone_type")]
    public string? PhoneType { get; set; }

    /// <summary>The phone number, in its canonical international E.164 numbering plan format. Available only when you enable the Contact Telephone Number option in the Profile &amp; Settings for the merchant's PayPal account. Supports only the <c>national_number</c> property.</summary>
    [JsonProperty("phone_number")]
    public Phone? PhoneNumber { get; set; }

    /// <summary>The birth date of the PayPal account holder in <c>YYYY-MM-DD</c> format.</summary>
    [JsonProperty("birth_date")]
    public string? BirthDate { get; set; }

    /// <summary>The business name of the PayPal account holder (populated for business accounts only)</summary>
    [JsonProperty("business_name")]
    public string? BusinessName { get; set; }

    /// <summary>The tax information of the PayPal account holder. Required only for Brazilian PayPal account holder's. Both <c>tax_id</c> and <c>tax_id_type</c> are required.</summary>
    [JsonProperty("tax_info")]
    public TaxInfo? TaxInfo { get; set; }

    /// <summary>The address of the PayPal account holder. Supports only the <c>address_line_1</c>, <c>address_line_2</c>, <c>admin_area_1</c>, <c>admin_area_2</c>, <c>postal_code</c>, and <c>country_code</c> properties. Also referred to as the billing address of the customer.</summary>
    [JsonProperty("address")]
    public AddressPortable? Address { get; set; }

    /// <summary>Additional attributes associated with the use of a PayPal Wallet.</summary>
    [JsonProperty("attributes")]
    public PaypalWalletAttributesResponse? Attributes { get; set; }

    /// <summary>Provides additional details to process a payment using the PayPal wallet billing agreement or a vaulted payment method that has been stored or is intended to be stored.</summary>
    [JsonProperty("stored_credential")]
    public PaypalWalletStoredCredential? StoredCredential { get; set; }

    /// <summary>This field indicates the status of PayPal's Checkout experience throughout the order lifecycle. The values reflect the current stage of the checkout process.</summary>
    /// <seealso cref="PaypalWalletResponseExperienceStatus"/>
    [JsonProperty("experience_status")]
    public string? ExperienceStatus { get; set; }
}
