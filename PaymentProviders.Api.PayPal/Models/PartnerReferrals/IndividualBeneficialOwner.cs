using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

public class IndividualBeneficialOwner
{
    /// <summary>The encrypted party ID.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The name of the person.</summary>
    [JsonProperty("names")]
    public List<PersonName>? Names { get; set; }

    /// <summary>The citizenship country code of the person.</summary>
    [JsonProperty("citizenship")]
    public string? Citizenship { get; set; }

    /// <summary>The list of addresses associated with the person.</summary>
    [JsonProperty("addresses")]
    public List<PersonAddressDetail>? Addresses { get; set; }

    /// <summary>The list of phone numbers associated with the person.</summary>
    [JsonProperty("phones")]
    public List<PersonPhoneDetail>? Phones { get; set; }

    /// <summary>The person's birth details.</summary>
    [JsonProperty("birth_details")]
    public BirthDetails? BirthDetails { get; set; }

    /// <summary>A person's or party's related document data collected from the customer. For example SSN, ITIN, or business registration number collected from the user. Note: This field is not applicable for POST /v2/customer/partner-referrals API calls.</summary>
    [JsonProperty("documents")]
    public List<PersonDocument>? Documents { get; set; }

    /// <summary>The percentage of shares this person owns in the company.</summary>
    [JsonProperty("percentage_of_ownership")]
    public string? PercentageOfOwnership { get; set; }
}
