using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The shipping details.</summary>
public class SubscriptionShippingDetail
{
    /// <summary>The name of the party.</summary>
    [JsonProperty("name")]
    public ShippingDetailName? Name { get; set; }

    /// <summary>The email address of the recipient of the shipped items, which may belong to either the payer, or an alternate contact, for delivery.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>The phone number, in its canonical international E.164 numbering plan format.</summary>
    [JsonProperty("phone_number")]
    public ShippingDetailPhoneNumber? PhoneNumber { get; set; }

    /// <summary>A classification for the method of purchase fulfillment (e.g shipping, in-store pickup, etc). Either <c>type</c> or <c>options</c> may be present, but not both.</summary>
    /// <seealso cref="SubscriptionShippingDetailType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>An array of shipping options that the payee or merchant offers to the payer to ship or pick up their items.</summary>
    [JsonProperty("options")]
    public List<ShippingOption>? Options { get; set; }

    /// <summary>The portable international postal address. Maps to AddressValidationMetadata and HTML 5.1 Autofilling form controls: the autocomplete attribute.</summary>
    [JsonProperty("address")]
    public ShippingDetailAddress? Address { get; set; }
}
