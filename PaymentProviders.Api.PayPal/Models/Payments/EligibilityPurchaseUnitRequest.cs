using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Purchase unit for payment eligibility.</summary>
public class EligibilityPurchaseUnitRequest
{
    /// <summary>The total order amount with an optional breakdown that provides details, such as the total item amount, total tax amount, shipping, handling, insurance, and discounts, if any. If you specify <c>amount.breakdown</c>, the amount equals <c>item_total</c> plus <c>tax_total</c> plus <c>shipping</c> plus <c>handling</c> plus <c>insurance</c> minus <c>shipping_discount</c> minus discount. The amount must be a positive number. For listed of supported currencies and decimal precision, see the PayPal REST APIs Currency Codes.</summary>
    [JsonProperty("amount")]
    public AmountWithBreakdown? Amount { get; set; }

    /// <summary>The merchant who receives the funds and fulfills the order. The merchant is also known as the payee.</summary>
    [JsonProperty("payee")]
    public PayeeBase? Payee { get; set; }
}
