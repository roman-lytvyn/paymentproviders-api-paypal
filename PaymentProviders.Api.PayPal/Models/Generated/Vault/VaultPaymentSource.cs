using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The vaulted payment method details.</summary>
public class VaultPaymentSource
{
    /// <summary>Full representation of a Card Payment Token including network token.</summary>
    [JsonProperty("card")]
    public VaultCardResponse? Card { get; set; }

    [JsonProperty("paypal")]
    public VaultPaypalWalletResponse? Paypal { get; set; }

    [JsonProperty("venmo")]
    public VenmoResponse? Venmo { get; set; }

    /// <summary>A resource representing a response for Apple Pay.</summary>
    [JsonProperty("apple_pay")]
    public ApplePayPaymentTokenResponse? ApplePay { get; set; }
}
