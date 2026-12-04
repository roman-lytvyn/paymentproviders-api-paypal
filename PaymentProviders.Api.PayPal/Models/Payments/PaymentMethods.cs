using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>List of payment methods.</summary>
public class PaymentMethods
{
    /// <summary>PayPal payment method.</summary>
    [JsonProperty("paypal")]
    public Paypal? Paypal { get; set; }

    /// <summary>Venmo payment method.</summary>
    [JsonProperty("venmo")]
    public Venmo? Venmo { get; set; }

    /// <summary>PayPal Credit payment method.</summary>
    [JsonProperty("paypal_credit")]
    public PaymentMethodCommon? PaypalCredit { get; set; }

    /// <summary>PayPal Pay Later payment method.</summary>
    [JsonProperty("paypal_pay_later")]
    public PaymentMethodCommon? PaypalPayLater { get; set; }
}
