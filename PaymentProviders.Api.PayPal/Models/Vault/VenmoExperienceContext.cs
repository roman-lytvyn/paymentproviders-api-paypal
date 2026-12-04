using System;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A resource representing an experience context of vault a venmo account.</summary>
public class VenmoExperienceContext
{
    /// <summary>The label that overrides the business name in the PayPal account on the PayPal site. The pattern is defined by an external party and supports Unicode.</summary>
    [JsonProperty("brand_name")]
    public string? BrandName { get; set; }

    /// <summary>The shipping preference. This only applies to PayPal payment source.</summary>
    /// <seealso cref="VenmoExperienceContextShippingPreference"/>
    [JsonProperty("shipping_preference")]
    public string? ShippingPreference { get; set; }

    /// <summary>DEPRECATED. Vault Instruction on action to be performed after a successful payer approval.</summary>
    /// <seealso cref="VaultInstruction"/>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("vault_instruction")]
    public string? VaultInstruction { get; set; }

    /// <summary>User Action on action to be performed after a successful payer approval.</summary>
    /// <seealso cref="UserAction"/>
    [JsonProperty("user_action")]
    public string? UserAction { get; set; }
}
