using System.Globalization;

namespace PaymentProviders.Api.PayPal.Transport;

/// <summary>Collects the query parameters that have a value.</summary>
internal sealed class PayPalQuery
{
	private PayPalQuery(IDictionary<string, string> values) => Values = values;

	public IDictionary<string, string> Values { get; }

	public static PayPalQuery From(IDictionary<string, string>? source) =>
		new(source == null ? new Dictionary<string, string>() : new Dictionary<string, string>(source));

	public PayPalQuery Add(string name, string? value)
	{
		if (value != null)
			Values[name] = value;
		return this;
	}

	public PayPalQuery Add(string name, int? value) => Add(name, value?.ToString(CultureInfo.InvariantCulture));

	public PayPalQuery Add(string name, bool? value) => Add(name, value == null ? null : value.Value ? "true" : "false");
}
