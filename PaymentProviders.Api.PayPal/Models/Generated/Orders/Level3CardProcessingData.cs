using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The level 3 card processing data collections, If your merchant account has been configured for Level 3 processing this field will be passed to the processor on your behalf. Please contact your PayPal Technical Account Manager to define level 3 data for your business.</summary>
public class Level3CardProcessingData
{
    /// <summary>Use this field to break down the shipping cost included in the total purchase amount. The value provided here will not add to the total purchase amount. The value cannot be negative.</summary>
    [JsonProperty("shipping_amount")]
    public Money? ShippingAmount { get; set; }

    /// <summary>Use this field to break down the duty amount included in the total purchase amount. The value provided here will not add to the total purchase amount. The value cannot be negative.</summary>
    [JsonProperty("duty_amount")]
    public Money? DutyAmount { get; set; }

    /// <summary>Use this field to break down the discount amount included in the total purchase amount. The value provided here will not add to the total purchase amount. The value cannot be negative.</summary>
    [JsonProperty("discount_amount")]
    public Money? DiscountAmount { get; set; }

    /// <summary>The address of the person to whom to ship the items. Supports only the <c>address_line_1</c>, <c>address_line_2</c>, <c>admin_area_1</c>, <c>admin_area_2</c>, <c>postal_code</c>, and <c>country_code</c> properties.</summary>
    [JsonProperty("shipping_address")]
    public AddressPortable? ShippingAddress { get; set; }

    /// <summary>Use this field to specify the postal code of the shipping location.</summary>
    [JsonProperty("ships_from_postal_code")]
    public string? ShipsFromPostalCode { get; set; }

    /// <summary>A list of the items that were purchased with this payment. If your merchant account has been configured for Level 3 processing this field will be passed to the processor on your behalf.</summary>
    [JsonProperty("line_items")]
    public List<LineItem>? LineItems { get; set; }
}
