using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalPartnerReferralsApi
{
    [Post("/v2/customer/partner-referrals")]
    Task<ApiResponse<CreateReferralDataResponse>> Create([Body] ReferralData request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/customer/partner-referrals/{partnerReferralId}")]
    Task<ApiResponse<ReferralDataResponse>> Get(string partnerReferralId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
