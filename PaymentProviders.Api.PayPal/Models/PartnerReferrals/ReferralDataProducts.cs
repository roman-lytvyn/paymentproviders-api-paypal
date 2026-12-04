namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The PayPal product for which the customer is onboarded.</summary>
public static class ReferralDataProducts
{
    /// <summary>Alipay is a China-based payment method that allows customers to complete transactions online using their Alipay wallet. Include only if Alipay alone is required. You can use PPCP if all features are required.</summary>
    public const string Alipay = "ALIPAY";

    /// <summary>Bancontact is a Belgium-based payment method that allows customers to complete transactions online using their bank credentials. Include only if Bancontact alone is required. You can use PPCP if all features are required.</summary>
    public const string Bancontact = "BANCONTACT";

    /// <summary>Blik is a Poland-based payment method that allows customers to complete transactions online using their bank credentials. Include only if Blik alone is required. You can use PPCP if all features are required.</summary>
    public const string Blik = "BLIK";

    /// <summary>EPS is an Austria-based payment method that allows customers to complete transactions online using their bank credentials. Include only if EPS alone is required. You can use PPCP if all features are required.</summary>
    public const string Eps = "EPS";

    /// <summary>PayPal Complete Payments product, which includes Express Checkout, advanced credit and debit card payments, Apple Pay, and Google Pay. Use PPCP if all features are required.</summary>
    public const string Ppcp = "PPCP";

    /// <summary>Express checkout product.</summary>
    public const string ExpressCheckout = "EXPRESS_CHECKOUT";

    /// <summary>PayPal Alternative Payment Methods product. Include only if Apple Pay or Google Pay or both are required alone. You can use PPCP if all features are required.</summary>
    public const string PaymentMethods = "PAYMENT_METHODS";

    /// <summary>PayPal Advanced Vaulting product. Must be requested along with either EXPRESS_CHECKOUT or PPCP. Include only if ADVANCED_VAULTING alone is required. You can use PPCP if all features are required.</summary>
    public const string AdvancedVaulting = "ADVANCED_VAULTING";

    /// <summary>iDEAL is a Netherlands-based payment method that allows customers to complete transactions online using their bank credentials. Include only if iDEAL alone is required. You can use PPCP if all features are required.</summary>
    public const string Ideal = "IDEAL";

    /// <summary>MB Way is a Portugal-based payment method that allows customers to complete transactions online using their MB Way wallet. Include only if MB Way alone is required. You can use PPCP if all features are required.</summary>
    public const string MbWay = "MB_WAY";

    /// <summary>Multibanco is a Portugal-based payment method that allows customers to complete transactions online using their bank credentials or pay in cash at a bank branch. Include only if Multibanco alone is required. You can use PPCP if all features are required.</summary>
    public const string Multibanco = "MULTIBANCO";

    /// <summary>PayPal PayIn product.</summary>
    public const string PaypalCommercePlatformBusiness = "PAYPAL_COMMERCE_PLATFORM_BUSINESS";

    /// <summary>PayPal PLUS product.</summary>
    public const string Ppplus = "PPPLUS";

    /// <summary>Przelewy24 is a Poland-based payment method that allows customers to complete transactions online. Include only if Przelewy24 alone is required. You can use PPCP if all features are required.</summary>
    public const string Przelewy24 = "PRZELEWY24";

    /// <summary>Satispay is an Italy-based payment method that allows customers to complete transactions online using their bank credentials. Include only if Satispay alone is required. You can use PPCP if all features are required.</summary>
    public const string Satispay = "SATISPAY";

    /// <summary>Trustly is a payment method that allows customers from (Austria (AT), Germany (DE), Denmark (DK), Estonia (EE), Spain (ES), Finland (FI), Great Britain (GB), Lithuania (LT), Latvia (LV), Netherlands (NL), Norway (NO), Sweden (SE)) to complete transactions online using their bank credentials. Include only if Trustly alone is required. You can use PPCP if all features are required.</summary>
    public const string Trustly = "TRUSTLY";

    /// <summary>WeChat Pay is a China-based payment method that allows customers to complete transactions online using their WeChat Pay wallet. Include only if WeChat Pay alone is required. You can use PPCP if all features are required.</summary>
    public const string WechatPay = "WECHAT_PAY";

    /// <summary>PayPal Professional product.</summary>
    public const string WebsitePaymentPro = "WEBSITE_PAYMENT_PRO";

    /// <summary>PayPal Zettle in-person payments product.</summary>
    public const string Zettle = "ZETTLE";

    /// <summary>Hyperwallet payouts product</summary>
    public const string HyperwalletPayouts = "HYPERWALLET_PAYOUTS";

    /// <summary>Crypto payments product</summary>
    public const string CryptoPymts = "CRYPTO_PYMTS";
}
