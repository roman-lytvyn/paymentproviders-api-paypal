using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The invoicer business information that appears on the invoice.</summary>
public class InvoicerInfo
{
    /// <summary>Required. The business name of the party.</summary>
    [JsonProperty("business_name")]
    public string? BusinessName { get; set; }

    /// <summary>The orthography type based on the ISO 15924 names for scripts. Scipts are chosen based on most widely used writing systems.</summary>
    /// <seealso cref="Orthography"/>
    [JsonProperty("orthography")]
    public string? Orthography { get; set; }

    /// <summary>The first and Last name of the recipient.</summary>
    [JsonProperty("name")]
    public PersonName? Name { get; set; }

    /// <summary>The address of the recipient.</summary>
    [JsonProperty("address")]
    public AddressPortable? Address { get; set; }

    /// <summary>The invoicer email address, which must be listed in the user's PayPal profile. If you omit this value, notifications are sent from and to the primary email address but do not appear on the invoice.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>An array of invoicer's phone numbers. The invoicer can choose to hide the phone number on the invoice.</summary>
    [JsonProperty("phones")]
    public List<PhoneDetail>? Phones { get; set; }

    /// <summary>The invoicer's website.</summary>
    [JsonProperty("website")]
    public string? Website { get; set; }

    /// <summary>The invoicer's tax ID.</summary>
    [JsonProperty("tax_id")]
    public string? TaxId { get; set; }

    /// <summary>Any additional information. Includes business hours.</summary>
    [JsonProperty("additional_notes")]
    public string? AdditionalNotes { get; set; }

    /// <summary>The full URL to an external logo image. The logo image must not be larger than 250 pixels wide by 90 pixels high.</summary>
    [JsonProperty("logo_url")]
    public string? LogoUrl { get; set; }
}
