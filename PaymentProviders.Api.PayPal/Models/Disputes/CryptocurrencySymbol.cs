namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The cryptocurrency symbol or code ticker options. Assigned by liquidity providers and exchanges.</summary>
public static class CryptocurrencySymbol
{
    /// <summary>The ticker symbol for Bitcoin. https://en.wikipedia.org/wiki/Bitcoin.</summary>
    public const string Btc = "BTC";

    /// <summary>The ticker symbol for Ethereum. https://en.wikipedia.org/wiki/Ethereum.</summary>
    public const string Eth = "ETH";

    /// <summary>The ticker symbol for Bitcoin Cash. https://en.wikipedia.org/wiki/Bitcoin_Cash.</summary>
    public const string Bch = "BCH";

    /// <summary>The ticker symbol for Litecoin. https://en.wikipedia.org/wiki/Litecoin.</summary>
    public const string Ltc = "LTC";

    /// <summary>The ticker symbol for PayPal Coin. https://engineering.paypalcorp.com/confluence/display/BCDC/PayPal+Digital+Coin+%28PPDC%29+-+USDP+-+Top+Down+View+of+Requirements.</summary>
    public const string Pyusd = "PYUSD";

    /// <summary>The ticker symbol for Chainlink. https://en.wikipedia.org/wiki/Chainlink_(blockchain).</summary>
    public const string Link = "LINK";

    /// <summary>The ticker symbol for Solana. https://en.wikipedia.org/wiki/Solana_(blockchain_platform).</summary>
    public const string Sol = "SOL";

    /// <summary>The ticker symbol for Polygon.</summary>
    public const string Matic = "MATIC";
}
