using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payment source used to fund the payment.</summary>
public class PaymentSourceResponse
{
    /// <summary>The payment card to use to fund a payment. Card can be a credit or debit card.</summary>
    [JsonProperty("card")]
    public CardResponse? Card { get; set; }

    /// <summary>The PayPal Wallet response.</summary>
    [JsonProperty("paypal")]
    public PaypalWalletResponse? Paypal { get; set; }

    /// <summary>Information used to pay Bancontact.</summary>
    [JsonProperty("bancontact")]
    public Bancontact? Bancontact { get; set; }

    /// <summary>Information used to pay using BLIK.</summary>
    [JsonProperty("blik")]
    public Blik? Blik { get; set; }

    /// <summary>Information used to pay using eps.</summary>
    [JsonProperty("eps")]
    public Eps? Eps { get; set; }

    /// <summary>Information needed to pay using giropay.</summary>
    [JsonProperty("giropay")]
    public Giropay? Giropay { get; set; }

    /// <summary>Information used to pay using iDEAL.</summary>
    [JsonProperty("ideal")]
    public Ideal? Ideal { get; set; }

    /// <summary>Information used to pay using MyBank.</summary>
    [JsonProperty("mybank")]
    public Mybank? Mybank { get; set; }

    /// <summary>Information used to pay using P24(Przelewy24).</summary>
    [JsonProperty("p24")]
    public P24? P24 { get; set; }

    /// <summary>Information used to pay using Sofort.</summary>
    [JsonProperty("sofort")]
    public Sofort? Sofort { get; set; }

    /// <summary>Information needed to pay using Trustly.</summary>
    [JsonProperty("trustly")]
    public Trustly? Trustly { get; set; }

    /// <summary>Information needed to pay using ApplePay.</summary>
    [JsonProperty("apple_pay")]
    public ApplePay? ApplePay { get; set; }

    /// <summary>Google Pay Wallet payment data.</summary>
    [JsonProperty("google_pay")]
    public GooglePay? GooglePay { get; set; }

    /// <summary>Venmo wallet response.</summary>
    [JsonProperty("venmo")]
    public VenmoWalletResponse? Venmo { get; set; }

    /// <summary>Pay With Crypto details response object.</summary>
    [JsonProperty("crypto")]
    public Crypto? Crypto { get; set; }
}
