namespace PaymentProviders.Api.PayPal;

/// <summary>
/// A document attached to a dispute call. PayPal accepts <c>.jpg</c>, <c>.jpeg</c>, <c>.gif</c>, <c>.png</c> and
/// <c>.pdf</c> files smaller than 10 MB.
/// </summary>
public class PayPalFile
{
	public PayPalFile(Stream content, string fileName, string? contentType = null)
	{
		Content = content ?? throw new ArgumentNullException(nameof(content));
		FileName = fileName ?? throw new ArgumentNullException(nameof(fileName));
		ContentType = contentType;
	}

	public Stream Content { get; }

	public string FileName { get; }

	/// <summary>Media type; guessed from the file extension when not set.</summary>
	public string? ContentType { get; }

	/// <summary>Name of the multipart field, when it should differ from the one in the PayPal API reference.</summary>
	public string? PartName { get; set; }
}
