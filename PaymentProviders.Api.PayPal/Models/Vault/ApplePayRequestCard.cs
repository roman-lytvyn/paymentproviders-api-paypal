using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The payment card to be used to fund a payment. Can be a credit or debit card.</summary>
public class ApplePayRequestCard
{
    /// <summary>The payment card type.</summary>
    /// <seealso cref="CardType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The card brand or network. Typically used in the response.</summary>
    /// <seealso cref="ApplePayRequestCardBrand"/>
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    /// <summary>The portable international postal address. Maps to AddressValidationMetadata and HTML 5.1 Autofilling form controls: the autocomplete attribute.</summary>
    [JsonProperty("billing_address")]
    public ApplePayRequestCardBillingAddress? BillingAddress { get; set; }
}
