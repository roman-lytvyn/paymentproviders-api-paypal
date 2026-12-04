using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The customer's referral data that partners share with PayPal.</summary>
public class ReferralData
{
    /// <summary>List of owners in the account. There should be only one primary account owner which is mentioned in their role_type.</summary>
    [JsonProperty("individual_owners")]
    public List<IndividualOwner>? IndividualOwners { get; set; }

    /// <summary>Business entity of the account.</summary>
    [JsonProperty("business_entity")]
    public BusinessEntity? BusinessEntity { get; set; }

    /// <summary>Email address of the customer used to create the account.</summary>
    [JsonProperty("email")]
    public string? Email { get; set; }

    /// <summary>The preferred locale code to use in the onboarding flow for the customer.</summary>
    [JsonProperty("preferred_language_code")]
    public string? PreferredLanguageCode { get; set; }

    /// <summary>The partner's unique identifier for this customer in their system which can be used to track user in PayPal.</summary>
    [JsonProperty("tracking_id")]
    public string? TrackingId { get; set; }

    /// <summary>The configuration property that the partner intends to override for this onboarding request.</summary>
    [JsonProperty("partner_config_override")]
    public PartnerConfigOverride? PartnerConfigOverride { get; set; }

    /// <summary>Array of financial instruments attached to the customer's account.</summary>
    [JsonProperty("financial_instruments")]
    public FinancialInstruments? FinancialInstruments { get; set; }

    /// <summary>An array of operations to perform for the customer while they share their data.</summary>
    [JsonProperty("operations")]
    public List<Operation>? Operations { get; set; }

    /// <summary>An array of PayPal products to which the partner wants to onboard the customer.</summary>
    /// <seealso cref="ReferralDataProducts"/>
    [JsonProperty("products")]
    public List<string>? Products { get; set; }

    /// <summary>An array of capabilities which the partner wants to enable for the selected products. Supported only when products are specified.</summary>
    /// <seealso cref="Capabilities"/>
    [JsonProperty("capabilities")]
    public List<string>? Capabilities { get; set; }

    /// <summary>An array of dependent processes.</summary>
    [JsonProperty("outside_process_dependencies")]
    public List<object>? OutsideProcessDependencies { get; set; }

    /// <summary>An array of all consents that the partner has received from this seller. If <c>SHARE_DATA_CONSENT</c> is not granted, PayPal does not store customer data.</summary>
    [JsonProperty("legal_consents")]
    public List<LegalConsent>? LegalConsents { get; set; }

    /// <summary>Payout specific attributes.</summary>
    [JsonProperty("payout_attributes")]
    public PayoutAttributes? PayoutAttributes { get; set; }

    /// <summary>Legal Country Code.</summary>
    [JsonProperty("legal_country_code")]
    public string? LegalCountryCode { get; set; }
}
