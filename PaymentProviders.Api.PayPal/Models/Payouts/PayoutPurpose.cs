namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The purpose of the transaction.</summary>
public static class PayoutPurpose
{
    /// <summary>Awards payouts.</summary>
    public const string Awards = "AWARDS";

    /// <summary>Prizes payouts.</summary>
    public const string Prizes = "PRIZES";

    /// <summary>Donation payouts.</summary>
    public const string Donations = "DONATIONS";

    /// <summary>Payouts for goods sold.</summary>
    public const string Goods = "GOODS";

    /// <summary>Payouts for services provided.</summary>
    public const string Services = "SERVICES";

    /// <summary>Rebate payouts.</summary>
    public const string Rebates = "REBATES";

    /// <summary>Cashback payouts.</summary>
    public const string Cashback = "CASHBACK";

    /// <summary>Discount payouts.</summary>
    public const string Discounts = "DISCOUNTS";

    /// <summary>Payouts for any non-goods or services.</summary>
    public const string NonGoodsOrServices = "NON_GOODS_OR_SERVICES";
}
