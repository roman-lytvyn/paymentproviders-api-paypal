using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The setup payment method details.</summary>
public class SetupTokenResponsePaymentSource
{
    /// <summary>Full representation of a Card Payment Token including network token.</summary>
    [JsonProperty("card")]
    public SetupTokenResponsePaymentSourceCard? Card { get; set; }

    [JsonProperty("paypal")]
    public VaultPaypalWalletResponse? Paypal { get; set; }

    [JsonProperty("venmo")]
    public VenmoResponse? Venmo { get; set; }
}
