using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A Resource representing a request to vault a Bank used for ACH Debit.</summary>
public class BankRequest
{
    /// <summary>ACH Debit Instrument Details to be vaulted as the payment method.</summary>
    [JsonProperty("ach_debit")]
    public AchDebitRequest? AchDebit { get; set; }

    /// <summary>SEPA Debit Instrument Details to be vaulted as the payment method.</summary>
    [JsonProperty("sepa_debit")]
    public SepaDebitRequest? SepaDebit { get; set; }
}
