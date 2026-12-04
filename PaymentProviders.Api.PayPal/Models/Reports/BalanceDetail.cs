using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The Balance information.</summary>
public class BalanceDetail
{
    /// <summary>Currency Code of the balances listed.</summary>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>Optional field representing if the currency is primary currency or not.</summary>
    [JsonProperty("primary")]
    public bool? Primary { get; set; }

    /// <summary>The total amount in PayPal account. It is the sum of all the other balances.</summary>
    [JsonProperty("total_balance")]
    public Money? TotalBalance { get; set; }

    /// <summary>The amount of cash in an Account which is at the customer's disposal. This amount is captured at settlement cutoff time in the user's time zone as defined for the user.</summary>
    [JsonProperty("available_balance")]
    public Money? AvailableBalance { get; set; }

    /// <summary>Balance withheld in the account. The portion of funds that PayPal holds for the customer that is not currently at the customer's disposal.</summary>
    [JsonProperty("withheld_balance")]
    public Money? WithheldBalance { get; set; }
}
