using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Financial instruments attached to this account.</summary>
public class FinancialInstruments
{
    /// <summary>An array of banks attached to this managed account.</summary>
    [JsonProperty("banks")]
    public List<Bank>? Banks { get; set; }
}
