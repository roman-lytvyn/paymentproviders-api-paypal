using System.Net;
using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Saved payment methods. Saving one takes a buyer approval or card vaulting.</summary>
public class VaultTests : TestsBase
{
	[Test]
	public async Task ASetupTokenAwaitsTheBuyer()
	{
		var setup = Ok(await Client.SetupTokens.CreateAsync(new SetupTokenRequest
		{
			PaymentSource = new SetupTokenRequestPaymentSource { Paypal = new PaypalWalletRequest() }
		})).Value!;

		Ok(await Client.SetupTokens.GetAsync(setup.Id!));
		Refused(await Client.PaymentTokens.CreateAsync(new PaymentTokenRequest
		{
			PaymentSource = new DefinitionsPaymentSource { Token = new TokenIdRequest { Id = setup.Id, Type = "SETUP_TOKEN" } }
		}), HttpStatusCode.UnprocessableEntity, issue: "MISSING_BILLING_APPROVAL_TOKEN");
		Refused(await Client.PaymentTokens.ListAsync(setup.Customer!.Id!), HttpStatusCode.NotFound, issue: "CUSTOMER_ID_NOT_FOUND");
	}

	[Test]
	public async Task AnUnknownPaymentTokenIsNotFoundAndCanBeDeleted()
	{
		Refused(await Client.PaymentTokens.GetAsync("MISSING123"), HttpStatusCode.NotFound);
		Ok(await Client.PaymentTokens.DeleteAsync("MISSING123"));
	}
}
