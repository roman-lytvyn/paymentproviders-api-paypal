using System.Net;
using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Authorizations, captures and refunds. Making a real one takes a buyer approval or card processing.</summary>
public class PaymentsTests : TestsBase
{
	private const string Missing = "MISSING123";

	[Test]
	public async Task AnUnknownAuthorizationIsRefused()
	{
		NotFound(await Client.Authorizations.GetAsync(Missing));
		NotFound(await Client.Authorizations.CaptureAsync(Missing));
		NotFound(await Client.Authorizations.ReauthorizeAsync(Missing));
		NotFound(await Client.Authorizations.VoidAsync(Missing));
	}

	[Test]
	public async Task AnUnknownCaptureOrRefundIsRefused()
	{
		NotFound(await Client.Captures.GetAsync(Missing));
		NotFound(await Client.Captures.RefundAsync(Missing));
		NotFound(await Client.Refunds.GetAsync(Missing));
	}

	private static void NotFound(PayPalResponse response) => Refused(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
}
