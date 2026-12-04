using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The non-portable additional address details that are sometimes needed for compliance, risk, or other scenarios where fine-grain address information might be needed. Not portable with common third party and open source. Redundant with core fields. For example, <c>address_portable.address_line_1</c> is usually a combination of <c>address_details.street_number</c>, <c>street_name</c>, and <c>street_type</c>.</summary>
public class AddressDetails
{
    /// <summary>The street number.</summary>
    [JsonProperty("street_number")]
    public string? StreetNumber { get; set; }

    /// <summary>The street name. Just <c>Drury</c> in <c>Drury Lane</c>.</summary>
    [JsonProperty("street_name")]
    public string? StreetName { get; set; }

    /// <summary>The street type. For example, avenue, boulevard, road, or expressway.</summary>
    [JsonProperty("street_type")]
    public string? StreetType { get; set; }

    /// <summary>The delivery service. Post office box, bag number, or post office name.</summary>
    [JsonProperty("delivery_service")]
    public string? DeliveryService { get; set; }

    /// <summary>A named locations that represents the premise. Usually a building name or number or collection of buildings with a common name or number. For example, <c>Craven House</c>.</summary>
    [JsonProperty("building_name")]
    public string? BuildingName { get; set; }

    /// <summary>The first-order entity below a named building or location that represents the sub-premises. Usually a single building within a collection of buildings with a common name. Can be a flat, story, floor, room, or apartment.</summary>
    [JsonProperty("sub_building")]
    public string? SubBuilding { get; set; }
}
