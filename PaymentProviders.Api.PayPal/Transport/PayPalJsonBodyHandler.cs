using System.Net.Http.Headers;

namespace PaymentProviders.Api.PayPal.Transport;

/// <summary>
/// PayPal expects <c>Content-Type: application/json</c> on POST, PUT and PATCH calls also when there is nothing to
/// send, and rejects a literal <c>null</c> body. Some of its APIs, payment links among them, also reject a
/// <c>charset</c> parameter, so JSON requests are sent without one.
/// </summary>
internal sealed class PayPalJsonBodyHandler : DelegatingHandler
{
	public PayPalJsonBodyHandler(HttpMessageHandler innerHandler) : base(innerHandler)
	{
	}

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if ((request.Method == HttpMethod.Post || request.Method == HttpMethod.Put || request.Method.Method == "PATCH")
		    && await IsEmptyAsync(request.Content).ConfigureAwait(false))
		{
			var content = new ByteArrayContent(Array.Empty<byte>());
			content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
			request.Content = content;
		}
		else if (request.Content?.Headers.ContentType is { MediaType: "application/json" } contentType)
		{
			contentType.CharSet = null;
		}

		return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
	}

	private static async Task<bool> IsEmptyAsync(HttpContent? content)
	{
		if (content == null)
			return true;

		if (content.Headers.ContentType?.MediaType != "application/json")
			return false;

		// Streamed content has no length until it is buffered.
		await content.LoadIntoBufferAsync().ConfigureAwait(false);
		if (content.Headers.ContentLength > 4)
			return false;

		var body = await content.ReadAsStringAsync().ConfigureAwait(false);
		return body.Length == 0 || body == "null";
	}
}
