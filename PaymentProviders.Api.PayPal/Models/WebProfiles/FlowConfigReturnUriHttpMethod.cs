namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The HTTP method to use to redirect the customer to a return URL. Value is <c>GET</c> or <c>POST</c>.</summary>
public static class FlowConfigReturnUriHttpMethod
{
    /// <summary>GET</summary>
    public const string Get = "GET";

    /// <summary>POST</summary>
    public const string Post = "POST";
}
