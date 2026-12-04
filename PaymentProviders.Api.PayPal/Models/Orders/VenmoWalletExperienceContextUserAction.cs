namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Configures a Continue or Pay Now checkout flow.</summary>
public static class VenmoWalletExperienceContextUserAction
{
    /// <summary>After you redirect the customer to the Venmo payment page, a Continue button appears. Use this option when the final amount is not known when the checkout flow is initiated and you want to redirect the customer to the merchant page without processing the payment.</summary>
    public const string Continue = "CONTINUE";

    /// <summary>After you redirect the customer to the Venmo payment page, a Pay Now button appears. Use this option when the final amount is known when the checkout is initiated and you want to process the payment immediately when the customer clicks Pay Now.</summary>
    public const string PayNow = "PAY_NOW";
}
