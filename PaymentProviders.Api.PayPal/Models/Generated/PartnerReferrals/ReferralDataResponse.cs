using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The share referral data response.</summary>
public class ReferralDataResponse
{
    /// <summary>The ID to access the customer's data shared by the partner with PayPal.</summary>
    [JsonProperty("partner_referral_id")]
    public string? PartnerReferralId { get; set; }

    /// <summary>The payer ID of the partner who shared the referral data.</summary>
    [JsonProperty("submitter_payer_id")]
    public string? SubmitterPayerId { get; set; }

    /// <summary>The client ID of the partner who shared the referral data. This cliend ID will be returned only when the caller is determined as an internal partner, which means the scope of the caller's security context only have "https://uri.paypal.com/services/customer/partner-referrals", For more information, see Api Actor type in Typhoon service.</summary>
    [JsonProperty("submitter_client_id")]
    public string? SubmitterClientId { get; set; }

    /// <summary>The customer's referral data that partners share with PayPal.</summary>
    [JsonProperty("referral_data")]
    public ReferralData? ReferralData { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
