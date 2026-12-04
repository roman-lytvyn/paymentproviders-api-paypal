using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Additional attributes associated with the use of a PayPal Wallet.</summary>
public class PaypalWalletAttributesResponse
{
    /// <summary>The details about a saved PayPal Wallet payment source.</summary>
    [JsonProperty("vault")]
    public PaypalWalletVaultResponse? Vault { get; set; }

    /// <summary>An array of merchant cobranded cards used by buyer to complete an order. This array will be present if a merchant has onboarded their cobranded card with PayPal and provided corresponding label(s).</summary>
    [JsonProperty("cobranded_cards")]
    public List<CobrandedCard>? CobrandedCards { get; set; }
}
