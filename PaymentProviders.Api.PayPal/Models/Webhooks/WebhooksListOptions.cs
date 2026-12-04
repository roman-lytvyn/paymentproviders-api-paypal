using System.Collections.Generic;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Optional query parameters of <c>Webhooks.ListAsync</c>.</summary>
public class WebhooksListOptions
{
    /// <summary>Filters the webhooks in the response by an <c>anchor_id</c> entity type.</summary>
    /// <seealso cref="WebhooksListAnchorType"/>
    public string? AnchorType { get; set; }

    internal IDictionary<string, string> ToQuery() =>
        PayPalQuery.From(null)
            .Add("anchor_type", AnchorType)
            .Values;
}
