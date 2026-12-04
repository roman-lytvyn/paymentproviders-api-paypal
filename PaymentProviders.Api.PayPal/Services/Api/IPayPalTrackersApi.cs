using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using Refit;

namespace PaymentProviders.Api.PayPal.Services.Api;

internal interface IPayPalTrackersApi
{
    [Post("/v1/shipping/trackers-batch")]
    Task<ApiResponse<BatchTrackerCollection>> CreateBatch([Body] TrackerCollection? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/shipping/trackers")]
    Task<ApiResponse<TrackingTracker>> List([Query] IDictionary<string, string> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v1/shipping/trackers")]
    Task<ApiResponse<TrackerIdentifierCollection>> Create([Body] TrackerCollection? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v1/shipping/trackers/{id}")]
    Task<ApiResponse<TrackingTracker>> Get(string id, [Query] IDictionary<string, string> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v1/shipping/trackers/{id}")]
    Task<ApiResponse<string>> Update(string id, [Body] TrackingTracker? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
