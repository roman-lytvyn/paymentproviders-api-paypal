namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The action to take on the subscription if the initial payment for the setup fails.</summary>
public static class PaymentPreferencesOverrideSetupFeeFailureAction
{
    /// <summary>Continues the subscription if the initial payment for the setup fails.</summary>
    public const string Continue = "CONTINUE";

    /// <summary>Cancels the subscription if the initial payment for the setup fails.</summary>
    public const string Cancel = "CANCEL";
}
