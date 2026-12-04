using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Payment source constraint defines the payment methods that needs to be included/excluded for eligibility assessment. If not passed, all payment methods will be assessed for eligibility.</summary>
public class FindEligibleMethodsRequestPreferencesPaymentSourceConstraint
{
    /// <summary>Constraint type defines whether given payment sources needs to be included or excluded.</summary>
    /// <seealso cref="FindEligibleMethodsRequestPreferencesPaymentSourceConstraintConstraintType"/>
    [JsonProperty("constraint_type")]
    public string? ConstraintType { get; set; }

    /// <summary>Set of unique payment methods that will be included/excluded for eligibility assessment.</summary>
    /// <seealso cref="FindEligibleMethodsRequestPreferencesPaymentSourceConstraintPaymentSources"/>
    [JsonProperty("payment_sources")]
    public List<string>? PaymentSources { get; set; }
}
