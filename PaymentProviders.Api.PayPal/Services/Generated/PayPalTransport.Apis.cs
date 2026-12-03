using System.Net.Http;
using PaymentProviders.Api.PayPal.Services.Api;
using Refit;

namespace PaymentProviders.Api.PayPal.Transport;

internal sealed partial class PayPalTransport
{
    internal IPayPalOrdersApi OrdersApi { get; private set; } = null!;
    internal IPayPalAuthorizationsApi AuthorizationsApi { get; private set; } = null!;
    internal IPayPalCapturesApi CapturesApi { get; private set; } = null!;
    internal IPayPalPaymentMethodsApi PaymentMethodsApi { get; private set; } = null!;
    internal IPayPalRefundsApi RefundsApi { get; private set; } = null!;
    internal IPayPalPaymentTokensApi PaymentTokensApi { get; private set; } = null!;
    internal IPayPalSetupTokensApi SetupTokensApi { get; private set; } = null!;
    internal IPayPalPlansApi PlansApi { get; private set; } = null!;
    internal IPayPalSubscriptionsApi SubscriptionsApi { get; private set; } = null!;
    internal IPayPalProductsApi ProductsApi { get; private set; } = null!;
    internal IPayPalInvoicesApi InvoicesApi { get; private set; } = null!;
    internal IPayPalInvoiceTemplatesApi InvoiceTemplatesApi { get; private set; } = null!;
    internal IPayPalRecurringInvoicesApi RecurringInvoicesApi { get; private set; } = null!;
    internal IPayPalInvoiceRemindersApi InvoiceRemindersApi { get; private set; } = null!;
    internal IPayPalDisputesApi DisputesApi { get; private set; } = null!;
    internal IPayPalPayoutsApi PayoutsApi { get; private set; } = null!;
    internal IPayPalReportsApi ReportsApi { get; private set; } = null!;
    internal IPayPalTrackersApi TrackersApi { get; private set; } = null!;
    internal IPayPalWebhooksApi WebhooksApi { get; private set; } = null!;
    internal IPayPalWebhookEventsApi WebhookEventsApi { get; private set; } = null!;
    internal IPayPalPartnerReferralsApi PartnerReferralsApi { get; private set; } = null!;
    internal IPayPalWebProfilesApi WebProfilesApi { get; private set; } = null!;
    internal IPayPalPaymentLinksApi PaymentLinksApi { get; private set; } = null!;
    internal IPayPalExchangeRatesApi ExchangeRatesApi { get; private set; } = null!;
    internal IPayPalIdentityApi IdentityApi { get; private set; } = null!;

    private void CreateApis(HttpClient httpClient, RefitSettings refitSettings)
    {
        OrdersApi = RestService.For<IPayPalOrdersApi>(httpClient, refitSettings);
        AuthorizationsApi = RestService.For<IPayPalAuthorizationsApi>(httpClient, refitSettings);
        CapturesApi = RestService.For<IPayPalCapturesApi>(httpClient, refitSettings);
        PaymentMethodsApi = RestService.For<IPayPalPaymentMethodsApi>(httpClient, refitSettings);
        RefundsApi = RestService.For<IPayPalRefundsApi>(httpClient, refitSettings);
        PaymentTokensApi = RestService.For<IPayPalPaymentTokensApi>(httpClient, refitSettings);
        SetupTokensApi = RestService.For<IPayPalSetupTokensApi>(httpClient, refitSettings);
        PlansApi = RestService.For<IPayPalPlansApi>(httpClient, refitSettings);
        SubscriptionsApi = RestService.For<IPayPalSubscriptionsApi>(httpClient, refitSettings);
        ProductsApi = RestService.For<IPayPalProductsApi>(httpClient, refitSettings);
        InvoicesApi = RestService.For<IPayPalInvoicesApi>(httpClient, refitSettings);
        InvoiceTemplatesApi = RestService.For<IPayPalInvoiceTemplatesApi>(httpClient, refitSettings);
        RecurringInvoicesApi = RestService.For<IPayPalRecurringInvoicesApi>(httpClient, refitSettings);
        InvoiceRemindersApi = RestService.For<IPayPalInvoiceRemindersApi>(httpClient, refitSettings);
        DisputesApi = RestService.For<IPayPalDisputesApi>(httpClient, refitSettings);
        PayoutsApi = RestService.For<IPayPalPayoutsApi>(httpClient, refitSettings);
        ReportsApi = RestService.For<IPayPalReportsApi>(httpClient, refitSettings);
        TrackersApi = RestService.For<IPayPalTrackersApi>(httpClient, refitSettings);
        WebhooksApi = RestService.For<IPayPalWebhooksApi>(httpClient, refitSettings);
        WebhookEventsApi = RestService.For<IPayPalWebhookEventsApi>(httpClient, refitSettings);
        PartnerReferralsApi = RestService.For<IPayPalPartnerReferralsApi>(httpClient, refitSettings);
        WebProfilesApi = RestService.For<IPayPalWebProfilesApi>(httpClient, refitSettings);
        PaymentLinksApi = RestService.For<IPayPalPaymentLinksApi>(httpClient, refitSettings);
        ExchangeRatesApi = RestService.For<IPayPalExchangeRatesApi>(httpClient, refitSettings);
        IdentityApi = RestService.For<IPayPalIdentityApi>(httpClient, refitSettings);
    }
}
