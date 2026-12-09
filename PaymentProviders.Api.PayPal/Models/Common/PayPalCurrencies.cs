namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Currencies PayPal accepts for payments, as ISO-4217 codes.</summary>
public static class PayPalCurrencies
{
	/// <summary>Australian dollar.</summary>
	public const string Aud = "AUD";
	/// <summary>Brazilian real.</summary>
	public const string Brl = "BRL";
	/// <summary>Canadian dollar.</summary>
	public const string Cad = "CAD";
	/// <summary>Chinese renminbi.</summary>
	public const string Cny = "CNY";
	/// <summary>Czech koruna.</summary>
	public const string Czk = "CZK";
	/// <summary>Danish krone.</summary>
	public const string Dkk = "DKK";
	/// <summary>Euro.</summary>
	public const string Eur = "EUR";
	/// <summary>Hong Kong dollar.</summary>
	public const string Hkd = "HKD";
	/// <summary>Hungarian forint. Has no decimals: a decimal amount is rejected.</summary>
	public const string Huf = "HUF";
	/// <summary>Israeli new shekel.</summary>
	public const string Ils = "ILS";
	/// <summary>Japanese yen. Has no decimals: a decimal amount is rejected.</summary>
	public const string Jpy = "JPY";
	/// <summary>Mexican peso.</summary>
	public const string Mxn = "MXN";
	/// <summary>Malaysian ringgit.</summary>
	public const string Myr = "MYR";
	/// <summary>Norwegian krone.</summary>
	public const string Nok = "NOK";
	/// <summary>New Zealand dollar.</summary>
	public const string Nzd = "NZD";
	/// <summary>Philippine peso.</summary>
	public const string Php = "PHP";
	/// <summary>Polish zloty.</summary>
	public const string Pln = "PLN";
	/// <summary>Pound sterling.</summary>
	public const string Gbp = "GBP";
	/// <summary>Russian ruble.</summary>
	public const string Rub = "RUB";
	/// <summary>Swedish krona.</summary>
	public const string Sek = "SEK";
	/// <summary>Singapore dollar.</summary>
	public const string Sgd = "SGD";
	/// <summary>Swiss franc.</summary>
	public const string Chf = "CHF";
	/// <summary>Thai baht.</summary>
	public const string Thb = "THB";
	/// <summary>New Taiwan dollar. Has no decimals: a decimal amount is rejected.</summary>
	public const string Twd = "TWD";
	/// <summary>United States dollar.</summary>
	public const string Usd = "USD";
}
