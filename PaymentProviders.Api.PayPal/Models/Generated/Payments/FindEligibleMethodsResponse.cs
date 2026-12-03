using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Eligible payment methods along with applicable vault tokens, if requested.</summary>
public class FindEligibleMethodsResponse
{
    /// <summary>List of payment methods that are eligible.</summary>
    [JsonProperty("eligible_methods")]
    public PaymentMethods? EligibleMethods { get; set; }

    /// <summary>Payment tokens for vaulted instruments, if available. This object will be included only if include_vault_tokens is set to true in the request.</summary>
    [JsonProperty("payment_tokens")]
    public List<PaymentToken>? PaymentTokens { get; set; }
}
