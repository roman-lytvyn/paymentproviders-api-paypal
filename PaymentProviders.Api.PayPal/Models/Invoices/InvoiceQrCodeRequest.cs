using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The configuration for a QR code.</summary>
public class InvoiceQrCodeRequest
{
	/// <summary>The width, in pixels, of the QR code image. Value is from <c>150</c> to <c>500</c>.</summary>
	[JsonProperty("width")]
	public int? Width { get; set; }

	/// <summary>The height, in pixels, of the QR code image. Value is from <c>150</c> to <c>500</c>.</summary>
	[JsonProperty("height")]
	public int? Height { get; set; }

	/// <summary>The type of URL for which to generate a QR code. Valid values are <c>pay</c> and <c>details</c>.</summary>
	[JsonProperty("action")]
	public string? Action { get; set; }
}
