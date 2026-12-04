using System.Net;
using System.Text;

namespace PaymentProviders.Api.PayPal.UnitTests;

/// <summary>Records the requests and answers them; token requests are answered on its own.</summary>
public class StubHandler : HttpMessageHandler
{
	private readonly Func<HttpRequestMessage, HttpResponseMessage> _respond;

	public StubHandler(Func<HttpRequestMessage, HttpResponseMessage>? respond = null) =>
		_respond = respond ?? (_ => Json(HttpStatusCode.OK, "{}"));

	/// <summary>How the token endpoint answers.</summary>
	public Func<HttpResponseMessage> Token { get; set; } =
		() => Json(HttpStatusCode.OK, "{\"access_token\":\"token-1\",\"token_type\":\"Bearer\",\"expires_in\":32400}");

	public List<HttpRequestMessage> TokenRequests { get; } = new();

	public List<string> TokenBodies { get; } = new();

	public List<HttpRequestMessage> Requests { get; } = new();

	public List<string> Bodies { get; } = new();

	public List<string?> ContentTypes { get; } = new();

	public static HttpResponseMessage Json(HttpStatusCode status, string json) =>
		new(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		var body = request.Content == null ? "" : await request.Content.ReadAsStringAsync(cancellationToken);

		HttpResponseMessage response;
		if (request.RequestUri!.AbsolutePath == "/v1/oauth2/token")
		{
			TokenRequests.Add(request);
			TokenBodies.Add(body);
			response = Token();
		}
		else
		{
			Requests.Add(request);
			Bodies.Add(body);
			ContentTypes.Add(request.Content?.Headers.ContentType?.ToString());
			response = _respond(request);
		}

		response.RequestMessage ??= request;
		return response;
	}

	public PayPalApiClient Client(PayPalEnvironment environment = PayPalEnvironment.Sandbox) =>
		new(new PayPalApiSettings { ClientId = "client-id", ClientSecret = "client-secret", Environment = environment }, innerHandler: this);
}
