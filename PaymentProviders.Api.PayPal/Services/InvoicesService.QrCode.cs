using System.Text;
using Newtonsoft.Json;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

public sealed partial class InvoicesService
{
	/// <summary>
	/// Generate QR code. Generates a QR code for an invoice, by ID. The QR code is a PNG image in Base64-encoded format
	/// that corresponds to the invoice ID. The value is the PNG image itself, already decoded.
	/// </summary>
	public Task<PayPalResponse<byte[]>> GenerateQrCodeAsync(string invoiceId, InvoiceQrCodeRequest? request = null,
		PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.SendRequestAsync(
			new HttpRequestMessage(HttpMethod.Post, $"/v2/invoicing/invoices/{Uri.EscapeDataString(invoiceId)}/generate-qr-code")
			{
				Content = PayPalTransport.Json(request ?? new InvoiceQrCodeRequest())
			},
			requestOptions,
			ReadQrCode,
			cancellationToken);

	// The image arrives as Base64 text, wrapped in the single part of a multipart body.
	private static byte[] ReadQrCode(byte[] body)
	{
		var text = Encoding.ASCII.GetString(body).Trim();
		if (text.StartsWith("--", StringComparison.Ordinal))
		{
			var lines = text.Split('\n').Select(line => line.Trim()).ToList();
			var boundary = lines[0];
			text = string.Concat(lines
				.Skip(1)
				.SkipWhile(line => line.Length > 0)
				.TakeWhile(line => !line.StartsWith(boundary, StringComparison.Ordinal)));
		}

		try
		{
			return Convert.FromBase64String(text);
		}
		catch (FormatException ex)
		{
			throw new JsonException($"The QR code is not Base64: {ex.Message}", ex);
		}
	}
}
