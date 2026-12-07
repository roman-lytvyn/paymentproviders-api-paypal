using System.Net;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.UnitTests;

public class RequestTests
{
	[Test]
	public async Task OptionsBecomeHeaders()
	{
		var stub = new StubHandler();

		await stub.Client().Orders.GetAsync("ORDER-1", requestOptions: new PayPalRequestOptions
		{
			RequestId = "request-1",
			AuthAssertion = "assertion-1",
			PartnerAttributionId = "partner-1",
			MockResponse = "mock-1",
			Prefer = "return=representation",
			ClientMetadataId = "metadata-1",
			EnforceIso8601Format = true
		});

		var headers = stub.Requests[0].Headers;
		Assert.That(headers.GetValues("PayPal-Request-Id"), Is.EqualTo(new[] { "request-1" }));
		Assert.That(headers.GetValues("PayPal-Auth-Assertion"), Is.EqualTo(new[] { "assertion-1" }));
		Assert.That(headers.GetValues("PayPal-Partner-Attribution-Id"), Is.EqualTo(new[] { "partner-1" }));
		Assert.That(headers.GetValues("PayPal-Mock-Response"), Is.EqualTo(new[] { "mock-1" }));
		Assert.That(headers.GetValues("Prefer"), Is.EqualTo(new[] { "return=representation" }));
		Assert.That(headers.GetValues("PayPal-Client-Metadata-Id"), Is.EqualTo(new[] { "metadata-1" }));
		Assert.That(headers.GetValues("PayPal-Enforce-ISO8601-Format"), Is.EqualTo(new[] { "true" }));
	}

	[Test]
	public async Task ThePartnerAttributionIdOfTheSettingsIsSent()
	{
		var stub = new StubHandler();
		var client = new PayPalApiClient(new PayPalApiSettings { ClientId = "id", ClientSecret = "secret", PartnerAttributionId = "partner-1" }, innerHandler: stub);

		await client.Orders.GetAsync("ORDER-1");

		Assert.That(stub.Requests[0].Headers.GetValues("PayPal-Partner-Attribution-Id"), Is.EqualTo(new[] { "partner-1" }));
	}

	[Test]
	public async Task OnlyTheFilledMembersAreSent()
	{
		var stub = new StubHandler();

		await stub.Client().Invoices.GenerateQrCodeAsync("INV-1", new InvoiceQrCodeRequest { Width = 200 });

		Assert.That(stub.Bodies[0], Is.EqualTo("{\"width\":200}"));
	}

	[TestCase(true)]
	[TestCase(false)]
	public async Task ACallWithoutABodyIsStillDeclaredAsJson(bool withBodyParameter)
	{
		var stub = new StubHandler();
		var client = stub.Client();

		if (withBodyParameter)
			await client.Orders.CaptureAsync("ORDER-1");
		else
			await client.Invoices.CancelRemindersAsync("INV-1");

		Assert.That(stub.ContentTypes[0], Is.EqualTo("application/json"));
		Assert.That(stub.Bodies[0], Is.Empty);
	}

	[TestCase("--part\r\nContent-Disposition: form-data; name=\"image\"\r\nContent-Type: text/plain\r\n\r\nAQID\r\n--part--\r\n")]
	[TestCase("--part\r\nContent-Type: text/plain\r\n\r\nAQ\r\nID\r\n--part--")]
	[TestCase("AQID")]
	public async Task TheQrCodeImageIsDecoded(string body)
	{
		var stub = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body) });

		var result = await stub.Client().Invoices.GenerateQrCodeAsync("INV-1");

		Assert.That(result.Value, Is.EqualTo(new byte[] { 1, 2, 3 }));
	}

	[Test]
	public async Task AnUnreadableQrCodeIsAnError()
	{
		var stub = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("not an image") });

		var result = await stub.Client().Invoices.GenerateQrCodeAsync("INV-1");

		Assert.That(result.IsSuccess, Is.False);
		Assert.That(result.Value, Is.Null);
	}

	[TestCase("-----BEGIN CERTIFICATE-----")]
	[TestCase("\"-----BEGIN CERTIFICATE-----\"")]
	public async Task TheCallbackCertificateIsReturnedAsText(string body)
	{
		var stub = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body) });

		var result = await stub.Client().Orders.GetCallbackCertificateAsync("CERT-1");

		Assert.That(result.Value, Is.EqualTo("-----BEGIN CERTIFICATE-----"));
	}

	[Test]
	public async Task ADisputeCallWithoutFilesIsSentAsJson()
	{
		var stub = new StubHandler();

		await stub.Client().Disputes.AcceptClaimAsync("PP-D-1", new AcceptClaimRequest { Note = "note" });

		Assert.That(stub.Requests[0].RequestUri!.AbsolutePath, Is.EqualTo("/v1/customer/disputes/PP-D-1/accept-claim"));
		Assert.That(stub.ContentTypes[0], Is.EqualTo("application/json"));
		Assert.That(JObject.Parse(stub.Bodies[0])["note"]!.Value<string>(), Is.EqualTo("note"));
	}

	[Test]
	public async Task JsonBodiesAreSentWithoutACharset()
	{
		var stub = new StubHandler();

		await stub.Client().PaymentLinks.CreateAsync(new PaymentResourceEntity { IntegrationMode = "LINK", Type = "BUY_NOW" });

		Assert.That(stub.ContentTypes[0], Is.EqualTo("application/json"));
		Assert.That(stub.Bodies[0], Does.Contain("BUY_NOW"));
	}

	[Test]
	public async Task ADisputeCallWithFilesIsSentAsMultipart()
	{
		var stub = new StubHandler();
		var file = new PayPalFile(new MemoryStream("content"u8.ToArray()), "proof.pdf");

		await stub.Client().Disputes.ProvideEvidenceAsync("PP-D-1",
			new DisputeEvidenceRequest { Evidences = new List<Evidence> { new() { Notes = "note" } } }, new[] { file });

		Assert.That(stub.ContentTypes[0], Does.StartWith("multipart/form-data"));
		Assert.That(stub.Bodies[0], Does.Contain("name=\"input\"").And.Contain("{\"evidences\":[{").And.Contain("Content-Type: application/json"));
		Assert.That(stub.Bodies[0], Does.Contain("name=\"evidence-file\"; filename=\"proof.pdf\"").And.Contain("Content-Type: application/pdf").And.Contain("content"));
	}

	[Test]
	public async Task TheNameOfAFileFieldCanBeChanged()
	{
		var stub = new StubHandler();
		var file = new PayPalFile(new MemoryStream(new byte[] { 1 }), "proof.png") { PartName = "file1" };

		await stub.Client().Disputes.ProvideSupportingInfoAsync("PP-D-1", files: new[] { file });

		Assert.That(stub.Bodies[0], Does.Contain("name=\"file1\"").And.Not.Contain("name=\"input\""));
	}
}
