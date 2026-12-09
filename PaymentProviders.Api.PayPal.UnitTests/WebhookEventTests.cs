using Newtonsoft.Json;
using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.UnitTests;

public class WebhookEventTests
{
	[Test]
	public void Resource_IsReadIntoTheTypedPropertyOfItsKind()
	{
		var json = "{\"id\":\"WH-1\",\"event_type\":\"PAYMENT.CAPTURE.COMPLETED\",\"resource_type\":\"capture\",\"resource\":{\"id\":\"CAP-1\"}}";

		var parsed = JsonConvert.DeserializeObject<PayPalEvent>(json)!;

		Assert.That(parsed.Id, Is.EqualTo("WH-1"));
		Assert.That(parsed.EventType, Is.EqualTo("PAYMENT.CAPTURE.COMPLETED"));
		Assert.That(parsed.Capture?.Id, Is.EqualTo("CAP-1"));
		Assert.That(parsed.Other, Is.Null);
	}

	[Test]
	public void Resource_OfAnUnknownKind_IsKeptInOther()
	{
		var json = "{\"id\":\"WH-2\",\"resource_type\":\"plan\",\"resource\":{\"id\":\"P-1\"}}";

		var parsed = JsonConvert.DeserializeObject<PayPalEvent>(json)!;

		Assert.That(parsed.Capture, Is.Null);
		Assert.That((string?)parsed.Other?["id"], Is.EqualTo("P-1"));
	}
}
