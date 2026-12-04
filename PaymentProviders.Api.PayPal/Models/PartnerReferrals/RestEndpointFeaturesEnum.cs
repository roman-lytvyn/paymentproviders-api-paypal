namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The REST endpoint.</summary>
public static class RestEndpointFeaturesEnum
{
    /// <summary>Payout feature.</summary>
    public const string Payouts = "PAYOUTS";

    /// <summary>Payment feature.</summary>
    public const string Payment = "PAYMENT";

    /// <summary>Refund feature.</summary>
    public const string Refund = "REFUND";

    /// <summary>Future Payment feature.</summary>
    public const string FuturePayment = "FUTURE_PAYMENT";

    /// <summary>Direct Payment feature.</summary>
    public const string DirectPayment = "DIRECT_PAYMENT";

    /// <summary>Partner fee feature.</summary>
    public const string PartnerFee = "PARTNER_FEE";

    /// <summary>Delay funds disbursement feature.</summary>
    public const string DelayFundsDisbursement = "DELAY_FUNDS_DISBURSEMENT";

    /// <summary>Read seller dispute feature.</summary>
    public const string ReadSellerDispute = "READ_SELLER_DISPUTE";

    /// <summary>update seller dispute feature.</summary>
    public const string UpdateSellerDispute = "UPDATE_SELLER_DISPUTE";

    /// <summary>Advanced transaction search feature.</summary>
    public const string AdvancedTransactionsSearch = "ADVANCED_TRANSACTIONS_SEARCH";

    /// <summary>Sweep funds external sink feature.</summary>
    public const string SweepFundsExternalSink = "SWEEP_FUNDS_EXTERNAL_SINK";

    /// <summary>Access merchant information feature.</summary>
    public const string AccessMerchantInformation = "ACCESS_MERCHANT_INFORMATION";

    /// <summary>Tracking Shipment readwrite feature.</summary>
    public const string TrackingShipmentReadwrite = "TRACKING_SHIPMENT_READWRITE";

    /// <summary>Invoice readwrite feature.</summary>
    public const string InvoiceReadWrite = "INVOICE_READ_WRITE";

    /// <summary>Read the buyer disputes.</summary>
    public const string DisputeReadBuyer = "DISPUTE_READ_BUYER";

    /// <summary>Update the buyer disputes.</summary>
    public const string UpdateCustomerDisputes = "UPDATE_CUSTOMER_DISPUTES";

    /// <summary>Manage the payment methods that my customers save.</summary>
    public const string Vault = "VAULT";

    /// <summary>Obtain prior approval for future payments(billing agreements).</summary>
    public const string BillingAgreement = "BILLING_AGREEMENT";

    /// <summary>Execute a withdrawal and fetch details of a withdrawal</summary>
    public const string Withdrawals = "WITHDRAWALS";

    /// <summary>Read and update linked financial instruments information.</summary>
    public const string LinkedFinancialInstruments = "LINKED_FINANCIAL_INSTRUMENTS";

    /// <summary>Read and update business and user information.</summary>
    public const string UserProfile = "USER_PROFILE";

    /// <summary>Read PayPal risk data from a transaction</summary>
    public const string TransactionRiskData = "TRANSACTION_RISK_DATA";

    /// <summary>Read the merchant balance amount.</summary>
    public const string PaypalBalance = "PAYPAL_BALANCE";

    /// <summary>Read the exchange currency rate for withdraw.</summary>
    public const string ExchangeCurrency = "EXCHANGE_CURRENCY";

    /// <summary>Allow user to screen media/text content.</summary>
    public const string ScreenContent = "SCREEN_CONTENT";

    /// <summary>Fetch content moderation results.</summary>
    public const string ScreenContentDecisions = "SCREEN_CONTENT_DECISIONS";

    /// <summary>Invalidate media cache.</summary>
    public const string MediaInvalidateCacheReadwrite = "MEDIA_INVALIDATE_CACHE_READWRITE";

    /// <summary>Allows uploading and searching of media.</summary>
    public const string MediaDigitalassetsReadwrite = "MEDIA_DIGITALASSETS_READWRITE";

    /// <summary>Allows deleting media.</summary>
    public const string MediaDigitalassetsDelete = "MEDIA_DIGITALASSETS_DELETE";

    /// <summary>Permission to perform administrative functions using Commerce Admin APIs to manage store.</summary>
    public const string CommerceAdmin = "COMMERCE_ADMIN";
}
