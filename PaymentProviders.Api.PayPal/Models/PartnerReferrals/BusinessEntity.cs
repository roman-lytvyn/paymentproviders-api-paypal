using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

public class BusinessEntity
{
    /// <summary>Information related to the business like the nature of business, started date etc.</summary>
    [JsonProperty("business_type")]
    public BusinessTypeInfo? BusinessType { get; set; }

    /// <summary>Information related to the business like the nature of business, started date etc.</summary>
    [JsonProperty("business_industry")]
    public BusinessIndustry? BusinessIndustry { get; set; }

    /// <summary>Business incorporation information.</summary>
    [JsonProperty("business_incorporation")]
    public BusinessEntityBusinessIncorporation? BusinessIncorporation { get; set; }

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

    /// <summary>List of beneficial owners part of the entity. They can be either a Person or a business entity.</summary>
    [JsonProperty("beneficial_owners")]
    public BeneficialOwners? BeneficialOwners { get; set; }

    /// <summary>List of Directors present as part of the business entity.</summary>
    [JsonProperty("office_bearers")]
    public List<OfficeBearer>? OfficeBearers { get; set; }

    /// <summary>The range for the total annual sales volume of the business.</summary>
    [JsonProperty("annual_sales_volume_range")]
    public CurrencyRange? AnnualSalesVolumeRange { get; set; }

    /// <summary>The range for the average monthly volume of the business.</summary>
    [JsonProperty("average_monthly_volume_range")]
    public CurrencyRange? AverageMonthlyVolumeRange { get; set; }

    /// <summary>The account's purpose code.</summary>
    /// <seealso cref="PayoutPurposeCode"/>
    [JsonProperty("purpose_code")]
    public List<string>? PurposeCode { get; set; }

    /// <summary>The business goals description. For example, a mission statement.</summary>
    [JsonProperty("business_description")]
    public string? BusinessDescription { get; set; }
}
