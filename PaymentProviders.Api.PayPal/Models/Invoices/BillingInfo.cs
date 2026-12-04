using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The billing information of the invoice recipient. Includes name, address, email, phone, and language.</summary>
public class BillingInfo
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

    /// <summary>The invoice recipient email address. If you omit this value, the invoice is payable and a notification email is not sent.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>The invoice recipient's phone numbers. Extension number is not supported.</summary>
    [JsonProperty("phones")]
    public List<PhoneDetail>? Phones { get; set; }

    /// <summary>Any additional information about the recipient.</summary>
    [JsonProperty("additional_info")]
    public string? AdditionalInfo { get; set; }

    /// <summary>The language in which to show the invoice recipient's email message. Used only when the recipient does not have a PayPal account. If you omit the language and the recipient does not have a PayPal account, the email message is sent in the language of the merchant's PayPal account.</summary>
    [JsonProperty("language")]
    public string? Language { get; set; }
}
