namespace PaymentProviders.Api.PayPal;

/// <summary>PayPal environment a client talks to.</summary>
public enum PayPalEnvironment
{
	/// <summary>Test environment, <c>https://api-m.sandbox.paypal.com</c>.</summary>
	Sandbox,

	/// <summary>Real money, <c>https://api-m.paypal.com</c>.</summary>
	Live
}
