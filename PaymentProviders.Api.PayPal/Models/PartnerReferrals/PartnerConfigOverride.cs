using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The preference to customize the web experience of the customer by overriding that is set at the Partner's Account.</summary>
public class PartnerConfigOverride
{
    /// <summary>The URL to which to redirect the customer upon completion of the onboarding process.</summary>
    [JsonProperty("return_url")]
    public string? ReturnUrl { get; set; }

    /// <summary>The description of the return URL.</summary>
    [JsonProperty("return_url_description")]
    public string? ReturnUrlDescription { get; set; }

    /// <summary>Indicates whether to show an add credit card page.</summary>
    [JsonProperty("show_add_credit_card")]
    public bool? ShowAddCreditCard { get; set; }
}
