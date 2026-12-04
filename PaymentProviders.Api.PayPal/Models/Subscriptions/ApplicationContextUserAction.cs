namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Configures the label name to <c>Continue</c> or <c>Subscribe Now</c> for subscription consent experience.</summary>
public static class ApplicationContextUserAction
{
    /// <summary>After you redirect the customer to the PayPal subscription consent page, a Continue button appears. Use this option when you want to control the activation of the subscription and do not want PayPal to activate the subscription.</summary>
    public const string Continue = "CONTINUE";

    /// <summary>After you redirect the customer to the PayPal subscription consent page, a Subscribe Now button appears. Use this option when you want PayPal to activate the subscription.</summary>
    public const string SubscribeNow = "SUBSCRIBE_NOW";
}
