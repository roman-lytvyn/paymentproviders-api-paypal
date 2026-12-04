using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The order shipping details.</summary>
public class ShippingWithTrackingDetails
{
    /// <summary>The name of the person to whom to ship the items. Supports only the <c>full_name</c> property.</summary>
    [JsonProperty("name")]
    public PayPalName? Name { get; set; }

    /// <summary>The email address of the recipient of the shipped items, which may belong to either the payer, or an alternate contact, for delivery.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>The phone number of the recipient of the shipped items, which may belong to either the payer, or an alternate contact, for delivery. Format - canonical international [E.164 numbering plan]</summary>
    [JsonProperty("phone_number")]
    public Phone? PhoneNumber { get; set; }

    /// <summary>A classification for the method of purchase fulfillment (e.g shipping, in-store pickup, etc). Either <c>type</c> or <c>options</c> may be present, but not both.</summary>
    /// <seealso cref="ShippingWithTrackingDetailsType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>An array of shipping options that the payee or merchant offers to the payer to ship or pick up their items.</summary>
    [JsonProperty("options")]
    public List<ShippingOption>? Options { get; set; }

    /// <summary>The address of the person to whom to ship the items. Supports only the <c>address_line_1</c>, <c>address_line_2</c>, <c>admin_area_1</c>, <c>admin_area_2</c>, <c>postal_code</c>, and <c>country_code</c> properties. <c>admin_area_1</c> is required for addresses located in Argentina, Brazil, China, Canada, India, Indonesia, Japan, Mexico, Thailand, and the United States.</summary>
    [JsonProperty("address")]
    public AddressPortable? Address { get; set; }

    /// <summary>An array of trackers for a transaction.</summary>
    [JsonProperty("trackers")]
    public List<Tracker>? Trackers { get; set; }
}
