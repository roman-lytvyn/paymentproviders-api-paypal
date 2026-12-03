using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

public sealed partial class InvoicesService
{
	/// <summary>
	/// Generate QR code. Generates a QR code for an invoice, by ID. The QR code is a PNG image in Base64-encoded format
	/// that corresponds to the invoice ID. The value is the response body exactly as PayPal sent it.
	/// </summary>
	public Task<PayPalResponse<byte[]>> GenerateQrCodeAsync(string invoiceId, InvoiceQrCodeRequest? request = null,
		PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.SendRequestAsync(
			new HttpRequestMessage(HttpMethod.Post, $"/v2/invoicing/invoices/{Uri.EscapeDataString(invoiceId)}/generate-qr-code")
			{
				Content = PayPalTransport.Json(request ?? new InvoiceQrCodeRequest())
			},
			requestOptions,
			body => body,
			cancellationToken);
}
