using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

public class BusinessBeneficialOwner
{
    /// <summary>Information related to the business like the nature of business, started date etc.</summary>
    [JsonProperty("business_type")]
    public BusinessTypeInfo? BusinessType { get; set; }

    /// <summary>Information related to the business like the nature of business, started date etc.</summary>
    [JsonProperty("business_industry")]
    public BusinessIndustry? BusinessIndustry { get; set; }

    /// <summary>Business incorporation information.</summary>
    [JsonProperty("business_incorporation")]
    public BusinessBeneficialOwnerBusinessIncorporation? BusinessIncorporation { get; set; }

    /// <summary>Name of the business.</summary>
    [JsonProperty("names")]
    public List<BusinessNameDetail>? Names { get; set; }

    /// <summary>Email addresses of the business.</summary>
    [JsonProperty("emails")]
    public List<Email>? Emails { get; set; }

    /// <summary>Website of the business.</summary>
    [JsonProperty("website")]
    public string? Website { get; set; }

    /// <summary>List of addresses associated with the business entity.</summary>
    [JsonProperty("addresses")]
    public List<BusinessAddressDetail>? Addresses { get; set; }

    /// <summary>List of phone number associated with the business.</summary>
    [JsonProperty("phones")]
    public List<BusinessPhoneDetail>? Phones { get; set; }

    /// <summary>Business Party related Document data collected from the customer.. For example SSN, ITIN, Business registration number that were collected from the user.</summary>
    [JsonProperty("documents")]
    public List<BusinessDocument>? Documents { get; set; }

    /// <summary>The percentage of shares this person owns in the company.</summary>
    [JsonProperty("percentage_of_ownership")]
    public string? PercentageOfOwnership { get; set; }
}
