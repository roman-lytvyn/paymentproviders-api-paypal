using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Information needed to pay using Venmo.</summary>
public class VenmoWalletRequest
{
    /// <summary>The PayPal-generated ID for the saved Venmo wallet payment_source. This ID should be stored on the merchant's server so the saved payment source can be used for future transactions.</summary>
    [JsonProperty("vault_id")]
    public string? VaultId { get; set; }

    /// <summary>The email address of the payer.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>Customizes the buyer experience during the approval process for payment with Venmo. Note: Partners and Marketplaces might configure <c>shipping_preference</c> during partner account setup, which overrides the request values.</summary>
    [JsonProperty("experience_context")]
    public VenmoWalletExperienceContext? ExperienceContext { get; set; }

    /// <summary>Additional attributes associated with the use of this wallet.</summary>
    [JsonProperty("attributes")]
    public VenmoWalletAttributes? Attributes { get; set; }
}
