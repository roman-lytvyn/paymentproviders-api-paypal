using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The bank account information.</summary>
public class Bank
{
    /// <summary>The user-provided short name for the user's bank account.</summary>
    [JsonProperty("nick_name")]
    public string? NickName { get; set; }

    /// <summary>The bank account number.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>The type of bank account.</summary>
    /// <seealso cref="BankAccountType"/>
    [JsonProperty("account_type")]
    public string? AccountType { get; set; }

    /// <summary>The primary currency code of the bank account.</summary>
    [JsonProperty("currency_code")]
    public string? CurrencyCode { get; set; }

    /// <summary>An array of instrument institute attributes. Used with the account number to uniquely identify the instrument. Value is: For banks with IBAN information, the IBAN number. For banks with BBAN information, the BBAN number. For banks with both IBAN and BBAN information, the IBAN number.</summary>
    [JsonProperty("identifiers")]
    public List<Identifier>? Identifiers { get; set; }

    /// <summary>The portable international postal address. Maps to AddressValidationMetadata and HTML 5.1 Autofilling form controls: the autocomplete attribute.</summary>
    [JsonProperty("branch_location")]
    public BankBranchLocation? BranchLocation { get; set; }

    /// <summary>Mandate for this bank account.</summary>
    [JsonProperty("mandate")]
    public Mandate? Mandate { get; set; }
}
