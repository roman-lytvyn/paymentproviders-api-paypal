using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payment source definition.</summary>
public class PaymentSource
{
    /// <summary>The payment card to use to fund a payment. Can be a credit or debit card. Note: Passing card number, cvv and expiry directly via the API requires PCI SAQ D compliance. *PayPal offers a mechanism by which you do not have to take on the PCI SAQ D burden by using hosted fields - refer to this Integration Guide*.</summary>
    [JsonProperty("card")]
    public CardRequest? Card { get; set; }

    /// <summary>The tokenized payment source to fund a payment.</summary>
    [JsonProperty("token")]
    public Token? Token { get; set; }

    /// <summary>Indicates that PayPal Wallet is the payment source. Main use of this selection is to provide additional instructions associated with this choice like vaulting.</summary>
    [JsonProperty("paypal")]
    public PaypalWallet? Paypal { get; set; }

    /// <summary>Bancontact is the most popular online payment in Belgium. More Details.</summary>
    [JsonProperty("bancontact")]
    public BancontactRequest? Bancontact { get; set; }

    /// <summary>BLIK is a mobile payment system, created by Polish Payment Standard in order to allow millions of users to pay in shops, payout cash in ATMs and make online purchases and payments. More Details.</summary>
    [JsonProperty("blik")]
    public BlikRequest? Blik { get; set; }

    /// <summary>The eps transfer is an online payment method developed by many Austrian banks. More Details.</summary>
    [JsonProperty("eps")]
    public EpsRequest? Eps { get; set; }

    /// <summary>Giropay is an Internet payment System in Germany, based on online banking. More Details.</summary>
    [JsonProperty("giropay")]
    public GiropayRequest? Giropay { get; set; }

    /// <summary>The Dutch payment method iDEAL is an online payment method that enables consumers to pay online through their own bank. More Details.</summary>
    [JsonProperty("ideal")]
    public IdealRequest? Ideal { get; set; }

    /// <summary>MyBank is an e-authorisation solution which enables safe digital payments and identity authentication through a consumer’s own online banking portal or mobile application. More Details.</summary>
    [JsonProperty("mybank")]
    public MybankRequest? Mybank { get; set; }

    /// <summary>P24 (Przelewy24) is a secure and fast online bank transfer service linked to all the major banks in Poland. More Details.</summary>
    [JsonProperty("p24")]
    public P24Request? P24 { get; set; }

    /// <summary>SOFORT Banking is a real-time bank transfer payment method that buyers use to transfer funds directly to merchants from their bank accounts. More Details.</summary>
    [JsonProperty("sofort")]
    public SofortRequest? Sofort { get; set; }

    /// <summary>Trustly is a payment method that allows customers to shop and pay from their bank account. More Details.</summary>
    [JsonProperty("trustly")]
    public TrustlyRequest? Trustly { get; set; }

    /// <summary>ApplePay payment source, allows buyer to pay using ApplePay, both on Web as well as on Native.</summary>
    [JsonProperty("apple_pay")]
    public ApplePayRequest? ApplePay { get; set; }

    /// <summary>Google Pay payment source, allows buyer to pay using Google Pay.</summary>
    [JsonProperty("google_pay")]
    public GooglePayRequest? GooglePay { get; set; }

    /// <summary>Information needed to indicate that Venmo is being used to fund the payment.</summary>
    [JsonProperty("venmo")]
    public VenmoWalletRequest? Venmo { get; set; }

    /// <summary>Indicates that Crypto Wallet is the payment source.</summary>
    [JsonProperty("crypto")]
    public CryptoRequest? Crypto { get; set; }
}
