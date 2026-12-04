using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The input field customization parameters.</summary>
public class InputFields
{
    /// <summary>Indicates whether PayPal displays shipping address fields on the experience pages. Value is: <c>0</c>. Displays the shipping address on the PayPal pages. <c>1</c>. Redacts shipping address fields from the PayPal pages. For digital goods, this field is required and must be <c>1</c>. <c>2</c>. Gets the shipping address from the customer's account profile.</summary>
    [JsonProperty("no_shipping")]
    public long? NoShipping { get; set; }

    /// <summary>Indicates whether to display the shipping address that is passed to this call rather than the one on file for this buyer on the PayPal experience pages. Value is: <c>0</c>. Displays the shipping address on file. <c>1</c>. Displays the shipping address specified in this call. the customer cannot edit this shipping address.</summary>
    [JsonProperty("address_override")]
    public long? AddressOverride { get; set; }
}
