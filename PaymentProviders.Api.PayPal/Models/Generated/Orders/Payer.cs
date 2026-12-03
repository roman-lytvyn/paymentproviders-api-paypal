using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The customer who approves and pays for the order. The customer is also known as the payer.</summary>
public class Payer
{
    /// <summary>The email address of the payer.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>The PayPal-assigned ID for the payer.</summary>
    [JsonProperty("payer_id")]
    public string? PayerId { get; set; }

    /// <summary>The name of the payer. Supports only the <c>given_name</c> and <c>surname</c> properties.</summary>
    [JsonProperty("name")]
    public PayPalName? Name { get; set; }

    /// <summary>The phone number of the customer. Available only when you enable the Contact Telephone Number option in the Profile &amp; Settings for the merchant's PayPal account. The <c>phone.phone_number</c> supports only <c>national_number</c>.</summary>
    [JsonProperty("phone")]
    public PhoneWithType? Phone { get; set; }

    /// <summary>The birth date of the payer in <c>YYYY-MM-DD</c> format.</summary>
    [JsonProperty("birth_date")]
    public string? BirthDate { get; set; }

    /// <summary>The tax information of the payer. Required only for Brazilian payer's. Both <c>tax_id</c> and <c>tax_id_type</c> are required.</summary>
    [JsonProperty("tax_info")]
    public TaxInfo? TaxInfo { get; set; }

    /// <summary>The address of the payer. Supports only the <c>address_line_1</c>, <c>address_line_2</c>, <c>admin_area_1</c>, <c>admin_area_2</c>, <c>postal_code</c>, and <c>country_code</c> properties. Also referred to as the billing address of the customer.</summary>
    [JsonProperty("address")]
    public AddressPortable? Address { get; set; }
}
