using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.UnitTests;

public class WebhookTests
{
	private const string Body = "{\"id\":\"WH-EVENT-1\",  \"amount\": 1.50}";

	private const string CertUrl = "https://api.sandbox.paypal.com/v1/notifications/certs/CERT-1";

	private RSA _key = null!;

	private string _pem = null!;

	[OneTimeSetUp]
	public void CreateCertificate()
	{
		_key = RSA.Create(2048);
		var request = new CertificateRequest("CN=webhook test", _key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
		using var certificate = request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(1));
		_pem = certificate.ExportCertificatePem();
	}

	[OneTimeTearDown]
	public void DisposeKey() => _key.Dispose();

	private PayPalWebhookHeaders Headers(string certUrl = CertUrl)
	{
		// The CRC32 of Body is computed by the table implementation below, independently of the library.
		var message = $"transmission-1|2026-01-02T03:04:05Z|webhook-1|{Crc32(Body)}";
		var signature = _key.SignData(Encoding.UTF8.GetBytes(message), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
		var values = new Dictionary<string, string>
		{
			["PAYPAL-TRANSMISSION-ID"] = "transmission-1",
			["PAYPAL-TRANSMISSION-TIME"] = "2026-01-02T03:04:05Z",
			["PAYPAL-TRANSMISSION-SIG"] = Convert.ToBase64String(signature),
			["PAYPAL-CERT-URL"] = certUrl,
			["PAYPAL-AUTH-ALGO"] = "SHA256withRSA"
		};
		return PayPalWebhookHeaders.From(name => values.GetValueOrDefault(name));
	}

	private static uint Crc32(string text)
	{
		var table = Enumerable.Range(0, 256).Select(i =>
		{
			var value = (uint)i;
			for (var bit = 0; bit < 8; bit++)
				value = (value & 1) != 0 ? 0xEDB88320u ^ (value >> 1) : value >> 1;
			return value;
		}).ToArray();
		return ~Encoding.UTF8.GetBytes(text).Aggregate(0xFFFFFFFFu, (crc, value) => table[(crc ^ value) & 0xFF] ^ (crc >> 8));
	}

	private StubHandler Certificates() => new(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(_pem) });

	[Test]
	public void TheReferenceCrcIsRight() => Assert.That(Crc32("123456789"), Is.EqualTo(0xCBF43926u));

	[Test]
	public async Task ASignedNotificationIsAccepted()
	{
		var stub = Certificates();
		var verifier = new PayPalWebhookVerifier(stub);

		Assert.That(await verifier.VerifyAsync(Headers(), "webhook-1", Body), Is.True);
		Assert.That(await verifier.VerifyAsync(Headers(), "webhook-1", Encoding.UTF8.GetBytes(Body)), Is.True);
		Assert.That(stub.Requests, Has.Count.EqualTo(1), "the certificate is downloaded once");
	}

	[Test]
	public async Task AChangedBodyOrWebhookIsRejected()
	{
		var verifier = new PayPalWebhookVerifier(Certificates());

		Assert.That(await verifier.VerifyAsync(Headers(), "webhook-1", Body.Replace("1.50", "9.50")), Is.False);
		Assert.That(await verifier.VerifyAsync(Headers(), "webhook-2", Body), Is.False);
	}

	[TestCase("http://api.paypal.com/cert")]
	[TestCase("https://paypal.com.example.com/cert")]
	[TestCase("https://example.com/paypal.com")]
	[TestCase("https://evilpaypal.com/cert")]
	[TestCase("https://api.paypal.com@example.com/cert")]
	[TestCase("not a url")]
	public async Task ACertificateFromElsewhereIsNotDownloaded(string certUrl)
	{
		var stub = Certificates();

		Assert.That(await new PayPalWebhookVerifier(stub).VerifyAsync(Headers(certUrl), "webhook-1", Body), Is.False);
		Assert.That(stub.Requests, Is.Empty);
	}

	[Test]
	public async Task MissingHeadersAreRejected()
	{
		var verifier = new PayPalWebhookVerifier(Certificates());

		Assert.That(await verifier.VerifyAsync(PayPalWebhookHeaders.From(_ => null), "webhook-1", Body), Is.False);
	}

	[Test]
	public async Task AnUnusableCertificateIsRejected()
	{
		var stub = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("nothing here") });

		Assert.That(await new PayPalWebhookVerifier(stub).VerifyAsync(Headers(), "webhook-1", Body), Is.False);
	}

	[Test]
	public async Task PayPalIsAskedWithTheBodyUnchanged()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.OK, "{\"verification_status\":\"SUCCESS\"}"));

		var result = await stub.Client().Webhooks.VerifySignatureAsync(Headers(), "webhook-1", Body);

		Assert.That(result.Value!.VerificationStatus, Is.EqualTo(WebhookVerificationStatus.Success));
		Assert.That(stub.Requests[0].RequestUri!.AbsolutePath, Is.EqualTo("/v1/notifications/verify-webhook-signature"));
		Assert.That(stub.Bodies[0], Does.Contain("\"webhook_id\":\"webhook-1\"").And.EndWith("\"webhook_event\":" + Body + "}"));
	}

	[TestCase("{} ,\"webhook_id\":\"other\"")]
	[TestCase("[1]")]
	[TestCase("not json")]
	public void ABodyThatIsNotOneObjectIsRefused(string body)
	{
		var client = new StubHandler().Client();

		Assert.ThrowsAsync<ArgumentException>(() => client.Webhooks.VerifySignatureAsync(Headers(), "webhook-1", body));
	}
}
