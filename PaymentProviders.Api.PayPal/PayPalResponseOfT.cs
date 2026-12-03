namespace PaymentProviders.Api.PayPal;

/// <summary>The outcome of a PayPal call that answers with a body.</summary>
public class PayPalResponse<T> : PayPalResponse
{
	/// <summary>The parsed body of a successful call; empty when PayPal answered without one.</summary>
	public T? Value { get; set; }
}
