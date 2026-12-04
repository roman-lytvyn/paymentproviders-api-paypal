using System;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Customizes the payer experience during the 3DS Approval for payment.</summary>
public class CardExperienceContext
{
    /// <summary>The URL where the customer will be redirected upon successfully completing the 3DS challenge.</summary>
    [JsonProperty("return_url")]
    public string? ReturnUrl { get; set; }

    /// <summary>The URL where the customer will be redirected upon cancelling the 3DS challenge.</summary>
    [JsonProperty("cancel_url")]
    public string? CancelUrl { get; set; }

    /// <summary>The label that overrides the business name in the PayPal account on the PayPal site. The pattern is defined by an external party and supports Unicode.</summary>
    [JsonProperty("brand_name")]
    public string? BrandName { get; set; }

    /// <summary>The BCP 47-formatted locale of pages that the PayPal vaulting experience shows. PayPal supports a five-character code. For example, <c>DA-DK</c>, <c>HE-IL</c>, <c>ID-ID</c>, <c>JA-JP</c>, <c>NO-NO</c>, <c>PT-BR</c>, <c>RU-RU</c>, <c>SV-SE</c>, <c>TH-TH</c>, <c>ZH-CN</c>, <c>ZH-HK</c>, or <c>ZH-TW</c>.</summary>
    [JsonProperty("locale")]
    public string? Locale { get; set; }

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
