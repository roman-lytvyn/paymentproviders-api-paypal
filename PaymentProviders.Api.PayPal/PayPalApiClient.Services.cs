using PaymentProviders.Api.PayPal.Services;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal;

public sealed partial class PayPalApiClient
{
    /// <summary>Operations of the PayPal Orders API.</summary>
    public OrdersService Orders { get; private set; } = null!;

    /// <summary>Authorized payments of the PayPal Payments API.</summary>
    public AuthorizationsService Authorizations { get; private set; } = null!;

    /// <summary>Captured payments of the PayPal Payments API.</summary>
    public CapturesService Captures { get; private set; } = null!;

    /// <summary>Eligible payment methods of the PayPal Payments API.</summary>
    public PaymentMethodsService PaymentMethods { get; private set; } = null!;

    /// <summary>Refunds of the PayPal Payments API.</summary>
    public RefundsService Refunds { get; private set; } = null!;

    /// <summary>Payment tokens of the PayPal Payment Method Tokens API.</summary>
    public PaymentTokensService PaymentTokens { get; private set; } = null!;

    /// <summary>Setup tokens of the PayPal Payment Method Tokens API.</summary>
    public SetupTokensService SetupTokens { get; private set; } = null!;

    /// <summary>Billing plans of the PayPal Subscriptions API.</summary>
    public PlansService Plans { get; private set; } = null!;

    /// <summary>Subscriptions of the PayPal Subscriptions API.</summary>
    public SubscriptionsService Subscriptions { get; private set; } = null!;

    /// <summary>Operations of the PayPal Catalog Products API.</summary>
    public ProductsService Products { get; private set; } = null!;

    /// <summary>Invoices of the PayPal Invoicing API.</summary>
    public InvoicesService Invoices { get; private set; } = null!;

    /// <summary>Invoice templates of the PayPal Invoicing API.</summary>
    public InvoiceTemplatesService InvoiceTemplates { get; private set; } = null!;

    /// <summary>Recurring invoices of the PayPal Invoicing API.</summary>
    public RecurringInvoicesService RecurringInvoices { get; private set; } = null!;

    /// <summary>Automatic reminders of the PayPal Invoicing API.</summary>
    public InvoiceRemindersService InvoiceReminders { get; private set; } = null!;

    /// <summary>Operations of the PayPal Disputes API.</summary>
    public DisputesService Disputes { get; private set; } = null!;

    /// <summary>Operations of the PayPal Payouts API.</summary>
    public PayoutsService Payouts { get; private set; } = null!;

    /// <summary>Transaction search, balances and summaries of the PayPal Transaction Search API.</summary>
    public ReportsService Reports { get; private set; } = null!;

    /// <summary>Operations of the PayPal Add Tracking API.</summary>
    public TrackersService Trackers { get; private set; } = null!;

    /// <summary>Webhooks of the PayPal Webhooks Management API.</summary>
    public WebhooksService Webhooks { get; private set; } = null!;

    /// <summary>Webhook events of the PayPal Webhooks Management API.</summary>
    public WebhookEventsService WebhookEvents { get; private set; } = null!;

    /// <summary>Operations of the PayPal Partner Referrals API.</summary>
    public PartnerReferralsService PartnerReferrals { get; private set; } = null!;

    /// <summary>Web experience profiles of the PayPal Payment Experience API.</summary>
    public WebProfilesService WebProfiles { get; private set; } = null!;

    /// <summary>Operations of the PayPal Payment Links and Buttons API.</summary>
    public PaymentLinksService PaymentLinks { get; private set; } = null!;

    /// <summary>Exchange rate quotes of the PayPal Pricing API.</summary>
    public ExchangeRatesService ExchangeRates { get; private set; } = null!;

    /// <summary>Operations of the PayPal Identity API.</summary>
    public IdentityService Identity { get; private set; } = null!;

    private void CreateServices(PayPalTransport transport)
    {
        Orders = new OrdersService(transport);
        Authorizations = new AuthorizationsService(transport);
        Captures = new CapturesService(transport);
        PaymentMethods = new PaymentMethodsService(transport);
        Refunds = new RefundsService(transport);
        PaymentTokens = new PaymentTokensService(transport);
        SetupTokens = new SetupTokensService(transport);
        Plans = new PlansService(transport);
        Subscriptions = new SubscriptionsService(transport);
        Products = new ProductsService(transport);
        Invoices = new InvoicesService(transport);
        InvoiceTemplates = new InvoiceTemplatesService(transport);
        RecurringInvoices = new RecurringInvoicesService(transport);
        InvoiceReminders = new InvoiceRemindersService(transport);
        Disputes = new DisputesService(transport);
        Payouts = new PayoutsService(transport);
        Reports = new ReportsService(transport);
        Trackers = new TrackersService(transport);
        Webhooks = new WebhooksService(transport);
        WebhookEvents = new WebhookEventsService(transport);
        PartnerReferrals = new PartnerReferralsService(transport);
        WebProfiles = new WebProfilesService(transport);
        PaymentLinks = new PaymentLinksService(transport);
        ExchangeRates = new ExchangeRatesService(transport);
        Identity = new IdentityService(transport);
    }
}
