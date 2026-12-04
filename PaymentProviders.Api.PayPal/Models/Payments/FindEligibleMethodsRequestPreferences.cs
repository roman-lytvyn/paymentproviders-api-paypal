using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Preferences of merchant/partner consuming the API.</summary>
public class FindEligibleMethodsRequestPreferences
{
    /// <summary>This field specifies the payment flow, expected to provide a hint about which payment action the customer is intending to perform.</summary>
    /// <seealso cref="FindEligibleMethodsRequestPreferencesPaymentFlow"/>
    [JsonProperty("payment_flow")]
    public string? PaymentFlow { get; set; }

    /// <summary>If this value is set to true, response will include confirmation if the customer has PayPal and/or Venmo accounts if they are eligible payment methods. Value defaults to false.</summary>
    [JsonProperty("include_account_details")]
    public bool? IncludeAccountDetails { get; set; }

    /// <summary>If this value is set to true, response will include vaulted token information if the eligible funding source has any instrument vaulted for the customer. Value defaults to false.</summary>
    [JsonProperty("include_vault_tokens")]
    public bool? IncludeVaultTokens { get; set; }

    /// <summary>Payment source constraint defines the payment methods that needs to be included/excluded for eligibility assessment. If not passed, all payment methods will be assessed for eligibility.</summary>
    [JsonProperty("payment_source_constraint")]
    public FindEligibleMethodsRequestPreferencesPaymentSourceConstraint? PaymentSourceConstraint { get; set; }
}
