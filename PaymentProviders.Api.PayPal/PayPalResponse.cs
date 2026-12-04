using System.Net;

namespace PaymentProviders.Api.PayPal;

/// <summary>The outcome of one PayPal call. API errors are returned here, not thrown.</summary>
public class PayPalResponse
{
	public HttpStatusCode StatusCode { get; set; }

	/// <summary>The error PayPal returned, when the call failed.</summary>
	public PayPalError? Error { get; set; }

	/// <summary>The <c>PayPal-Debug-Id</c> response header, useful when contacting PayPal support.</summary>
	public string? DebugId { get; set; }

	public bool IsSuccess => Error == null && (int)StatusCode >= 200 && (int)StatusCode < 300;
}
