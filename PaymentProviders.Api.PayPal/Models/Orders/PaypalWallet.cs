using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A resource that identifies a PayPal Wallet is used for payment.</summary>
public class PaypalWallet
{
    /// <summary>The PayPal-generated ID for the payment_source stored within the Vault.</summary>
    [JsonProperty("vault_id")]
    public string? VaultId { get; set; }

    /// <summary>The email address of the PayPal account holder.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>The name of the PayPal account holder. Supports only the <c>given_name</c> and <c>surname</c> properties.</summary>
    [JsonProperty("name")]
    public PayPalName? Name { get; set; }

    /// <summary>The phone number of the customer. Available only when you enable the Contact Telephone Number option in the Profile &amp; Settings for the merchant's PayPal account. The <c>phone.phone_number</c> supports only <c>national_number</c>.</summary>
    [JsonProperty("phone")]
    public PhoneWithType? Phone { get; set; }

    /// <summary>The birth date of the PayPal account holder in <c>YYYY-MM-DD</c> format.</summary>
    [JsonProperty("birth_date")]
    public string? BirthDate { get; set; }

    /// <summary>The tax information of the PayPal account holder. Required only for Brazilian PayPal account holder's. Both <c>tax_id</c> and <c>tax_id_type</c> are required.</summary>
    [JsonProperty("tax_info")]
    public TaxInfo? TaxInfo { get; set; }

    /// <summary>The address of the PayPal account holder. Supports only the <c>address_line_1</c>, <c>address_line_2</c>, <c>admin_area_1</c>, <c>admin_area_2</c>, <c>postal_code</c>, and <c>country_code</c> properties. Also referred to as the billing address of the customer.</summary>
    [JsonProperty("address")]
    public AddressPortable? Address { get; set; }

    /// <summary>Additional attributes associated with the use of this wallet.</summary>
    [JsonProperty("attributes")]
    public PaypalWalletAttributes? Attributes { get; set; }

    /// <summary>Customizes the payer experience during the approval process for payment with PayPal. Note: Partners and Marketplaces might configure <c>brand_name</c> and <c>shipping_preference</c> during partner account setup, which overrides the request values.</summary>
    [JsonProperty("experience_context")]
    public PaypalWalletExperienceContext? ExperienceContext { get; set; }

    /// <summary>The PayPal billing agreement ID. References an approved recurring payment for goods or services.</summary>
    [JsonProperty("billing_agreement_id")]
    public string? BillingAgreementId { get; set; }

    /// <summary>Provides additional details to process a payment using the PayPal wallet billing agreement or a vaulted payment method that has been stored or is intended to be stored.</summary>
    [JsonProperty("stored_credential")]
    public PaypalWalletStoredCredential? StoredCredential { get; set; }
}
