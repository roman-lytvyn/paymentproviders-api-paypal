using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payment method to vault with the instrument details.</summary>
public class SetupTokenRequestPaymentSource
{
    /// <summary>A Resource representing a request to vault a Card.</summary>
    [JsonProperty("card")]
    public SetupTokenRequestPaymentSourceCard? Card { get; set; }

    /// <summary>A resource representing a request to vault PayPal Wallet.</summary>
    [JsonProperty("paypal")]
    public PaypalWalletRequest? Paypal { get; set; }

    /// <summary>A resource representing a request to vault Venmo.</summary>
    [JsonProperty("venmo")]
    public VenmoRequest? Venmo { get; set; }

    /// <summary>A resource representing a request to vault Apple Pay.</summary>
    [JsonProperty("apple_pay")]
    public VaultApplePayRequest? ApplePay { get; set; }

    /// <summary>The Tokenized Payment Source representing a Request to Vault a Token.</summary>
    [JsonProperty("token")]
    public TokenIdRequest? Token { get; set; }

    /// <summary>A Resource representing a request to vault a Bank used for ACH Debit.</summary>
    [JsonProperty("bank")]
    public BankRequest? Bank { get; set; }
}
