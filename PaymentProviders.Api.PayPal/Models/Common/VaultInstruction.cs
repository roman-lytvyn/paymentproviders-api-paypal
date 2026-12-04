namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Vault Instruction on action to be performed after a successful payer approval.</summary>
public static class VaultInstruction
{
    /// <summary>Vault the payment method after API caller performs a successful POST on Payment Tokens.</summary>
    public const string OnCreatePaymentTokens = "ON_CREATE_PAYMENT_TOKENS";

    /// <summary>Vault the payment method on successful payer authentication and approval.</summary>
    public const string OnPayerApproval = "ON_PAYER_APPROVAL";
}
