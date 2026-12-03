using System.Net;
using System.Text;

namespace PaymentProviders.Api.PayPal.UnitTests;

public class ResponseTests
{
	private static StubHandler Answering(HttpStatusCode status, string body) => new(_ => StubHandler.Json(status, body));

	[Test]
	public async Task ASuccessfulAnswerIsParsed()
	{
		var stub = Answering(HttpStatusCode.OK,
			"{\"id\":\"ORDER-1\",\"status\":\"CREATED\",\"create_time\":\"2026-01-02T03:04:05Z\",\"links\":[{\"href\":\"https://example.com\",\"rel\":\"approve\"}]}");

		var result = await stub.Client().Orders.GetAsync("ORDER-1");

		Assert.That(result.IsSuccess, Is.True);
		Assert.That(result.Value!.Id, Is.EqualTo("ORDER-1"));
		Assert.That(result.Value.CreateTime, Is.EqualTo("2026-01-02T03:04:05Z"));
		Assert.That(result.Value.Links![0].Rel, Is.EqualTo("approve"));
	}

	[Test]
	public async Task AnApiErrorIsReturnedNotThrown()
	{
		var stub = Answering(HttpStatusCode.UnprocessableEntity,
			"{\"name\":\"UNPROCESSABLE_ENTITY\",\"message\":\"The request is semantically incorrect.\",\"debug_id\":\"debug-1\","
			+ "\"details\":[{\"issue\":\"ORDER_ALREADY_CAPTURED\",\"description\":\"Order already captured.\"}]}");

		var result = await stub.Client().Orders.CaptureAsync("ORDER-1");

		Assert.That(result.IsSuccess, Is.False);
		Assert.That(result.Value, Is.Null);
		Assert.That(result.Error!.Name, Is.EqualTo("UNPROCESSABLE_ENTITY"));
		Assert.That(result.Error.Details![0].Issue, Is.EqualTo("ORDER_ALREADY_CAPTURED"));
		Assert.That(result.DebugId, Is.EqualTo("debug-1"));
	}

	[Test]
	public async Task AnErrorOfAnOperationWithoutAResultIsReturned()
	{
		var stub = Answering(HttpStatusCode.NotFound, "{\"name\":\"RESOURCE_NOT_FOUND\"}");

		var result = await stub.Client().Orders.PatchAsync("ORDER-1");

		Assert.That(result.IsSuccess, Is.False);
		Assert.That(result.Error!.Name, Is.EqualTo("RESOURCE_NOT_FOUND"));
	}

	[TestCase("")]
	[TestCase("<html>Bad gateway</html>")]
	[TestCase("[1]")]
	public async Task AnErrorWithoutAReadableBodyStillHasAMessage(string body)
	{
		var stub = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.BadGateway) { Content = new StringContent(body, Encoding.UTF8) });

		var result = await stub.Client().Orders.GetAsync("ORDER-1");

		Assert.That(result.Error!.Name, Is.EqualTo("HTTP_ERROR"));
		Assert.That(result.Error.Message, Does.Contain("502"));
	}

	[Test]
	public async Task AnUnreadableSuccessIsAnError()
	{
		var result = await Answering(HttpStatusCode.OK, "{not json").Client().Orders.GetAsync("ORDER-1");

		Assert.That(result.IsSuccess, Is.False);
		Assert.That(result.Error!.Name, Is.EqualTo("UNREADABLE_RESPONSE"));
	}

	[Test]
	public async Task AnEmptySuccessHasNoValueAndNoError()
	{
		var stub = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.NoContent));

		var result = await stub.Client().Orders.GetAsync("ORDER-1");

		Assert.That(result.IsSuccess, Is.True);
		Assert.That(result.Value, Is.Null);
	}

	[Test]
	public async Task TheDebugIdHeaderIsExposed()
	{
		var stub = new StubHandler(_ =>
		{
			var response = StubHandler.Json(HttpStatusCode.OK, "{}");
			response.Headers.Add("Paypal-Debug-Id", "debug-2");
			return response;
		});

		var result = await stub.Client().Orders.GetAsync("ORDER-1");

		Assert.That(result.DebugId, Is.EqualTo("debug-2"));
	}
}
