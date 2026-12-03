using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>This object defines a customer in your system. Use it to manage customer profiles, save payment methods and contact details.</summary>
public class CustomerVaultPaymentTokensResponseCustomer
{
    /// <summary>The unique ID for a customer in merchant's or partner's system of records.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>Merchants and partners may already have a data-store where their customer information is persisted. Use merchant_customer_id to associate the PayPal-generated customer.id to your representation of a customer.</summary>
    [JsonProperty("merchant_customer_id")]
    public string? MerchantCustomerId { get; set; }
}
