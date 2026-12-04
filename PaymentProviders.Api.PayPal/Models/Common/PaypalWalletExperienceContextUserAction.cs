namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Configures a Continue or Pay Now checkout flow.</summary>
public static class PaypalWalletExperienceContextUserAction
{
    /// <summary>After you redirect the customer to the PayPal payment page, a Continue button appears. Use this option when the final amount is not known when the checkout flow is initiated and you want to redirect the customer to the merchant page without processing the payment.</summary>
    public const string Continue = "CONTINUE";

    /// <summary>After you redirect the customer to the PayPal payment page, a Pay Now button appears. Use this option when the final amount is known when the checkout is initiated and you want to process the payment immediately when the customer clicks Pay Now.</summary>
    public const string PayNow = "PAY_NOW";

    /// <summary>After you redirect the customer to the PayPal payment page, a Setup Now button appears. Use this option when no additional inputs are needed from merchant site and to create the billing agreement immediately when the customer clicks Setup Now.</summary>
    public const string SetupNow = "SETUP_NOW";
}
