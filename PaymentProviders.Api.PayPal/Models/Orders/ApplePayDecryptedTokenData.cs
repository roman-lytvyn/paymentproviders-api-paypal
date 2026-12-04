using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Information about the Payment data obtained by decrypting Apple Pay token.</summary>
public class ApplePayDecryptedTokenData
{
    /// <summary>The transaction amount for the payment that the payer has approved on apple platform.</summary>
    [JsonProperty("transaction_amount")]
    public Money? TransactionAmount { get; set; }

    /// <summary>Apple Pay tokenized credit card used to pay.</summary>
    [JsonProperty("tokenized_card")]
    public Card? TokenizedCard { get; set; }

    /// <summary>Apple Pay Hex-encoded device manufacturer identifier. The pattern is defined by an external party and supports Unicode.</summary>
    [JsonProperty("device_manufacturer_id")]
    public string? DeviceManufacturerId { get; set; }

    /// <summary>Indicates the type of payment data passed, in case of Non China the payment data is 3DSECURE and for China it is EMV.</summary>
    /// <seealso cref="ApplePayDecryptedTokenDataPaymentDataType"/>
    [JsonProperty("payment_data_type")]
    public string? PaymentDataType { get; set; }

    /// <summary>Apple Pay payment data object which contains the cryptogram, eci_indicator and other data.</summary>
    [JsonProperty("payment_data")]
    public ApplePayPaymentData? PaymentData { get; set; }
}
