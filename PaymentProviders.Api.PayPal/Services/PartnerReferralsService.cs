using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>Operations of the PayPal Partner Referrals API.</summary>
public sealed partial class PartnerReferralsService
{
    private readonly PayPalTransport _transport;

    internal PartnerReferralsService(PayPalTransport transport) => _transport = transport;

    /// <summary>Create partner referral. Creates a partner referral that is shared by the partner or API caller. The partner referral is used to onboard the seller, and contains the seller's personal, business, financial and operations.</summary>
    public Task<PayPalResponse<CreateReferralDataResponse>> CreateAsync(ReferralData request, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PartnerReferralsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Show referral data. Shows details by ID for referral data that was shared by the partner or API caller.</summary>
    public Task<PayPalResponse<ReferralDataResponse>> GetAsync(string partnerReferralId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PartnerReferralsApi.Get(partnerReferralId, _transport.Headers(requestOptions), cancellationToken));
}
