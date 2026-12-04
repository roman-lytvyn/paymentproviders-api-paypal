namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The account status indicates whether the buyer has verified the financial details associated with their PayPal account.</summary>
public static class PaypalWalletResponseAccountStatus
{
    /// <summary>The buyer has completed the verification of the financial details associated with this PayPal account. For example: confirming their bank account.</summary>
    public const string Verified = "VERIFIED";

    /// <summary>The buyer has not completed the verification of the financial details associated with this PayPal account. For example: confirming their bank account.</summary>
    public const string Unverified = "UNVERIFIED";
}
