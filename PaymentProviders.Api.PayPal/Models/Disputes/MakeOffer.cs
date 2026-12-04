using System;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A merchant request to make an offer to resolve a dispute.</summary>
public class MakeOffer
{
    /// <summary>The merchant's notes about the offer.</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }

    /// <summary>The amount proposed to resolve the dispute.</summary>
    [JsonProperty("offer_amount")]
    public Money? OfferAmount { get; set; }

    /// <summary>The return address for the item. Required when the customer must return an item to the merchant for the <c>MERCHANDISE_OR_SERVICE_NOT_AS_DESCRIBED</c> dispute reason, especially if the refund amount is less than the dispute amount.</summary>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("return_shipping_address")]
    public DisputeAddressPortable? ReturnShippingAddress { get; set; }

    /// <summary>Merchant provided information regarding return shipping address.</summary>
    [JsonProperty("return_shipping_address_info")]
    public ReturnShippingAddressInfo? ReturnShippingAddressInfo { get; set; }

    /// <summary>The merchant-provided ID of the invoice for the refund. This optional value maps the refund to an invoice ID in the merchant's system.</summary>
    [JsonProperty("invoice_id")]
    public string? InvoiceId { get; set; }

    /// <summary>The merchant-proposed offer type for the dispute.</summary>
    /// <seealso cref="OfferType"/>
    [JsonProperty("offer_type")]
    public string? OfferType { get; set; }
}
