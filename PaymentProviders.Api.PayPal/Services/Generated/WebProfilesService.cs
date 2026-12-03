using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>Web experience profiles of the PayPal Payment Experience API.</summary>
public sealed partial class WebProfilesService
{
    private readonly PayPalTransport _transport;

    internal WebProfilesService(PayPalTransport transport) => _transport = transport;

    /// <summary>List web experience profiles. Lists the latest 20 web experience profiles for a merchant or subject. To show details for these or additional profiles, you can show web experience profile details by ID.</summary>
    public Task<PayPalResponse<List<WebProfile>>> ListAsync(PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebProfilesApi.List(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create web experience profile. Creates a web experience profile. In the JSON request body, specify the profile name and details.</summary>
    public Task<PayPalResponse<WebProfile>> CreateAsync(WebProfile? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebProfilesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Show web experience profile details by ID. Shows details for a web experience profile, by ID.</summary>
    public Task<PayPalResponse<WebProfile>> GetAsync(string id, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.WebProfilesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update web experience profile. Updates a web experience profile, by ID. In the JSON request body, specify the profile details. If your request omits any profile parameters, any previously set values for those parameters are removed.</summary>
    public Task<PayPalResponse> UpdateAsync(string id, WebProfile? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.WebProfilesApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Partially update web experience profile. Partially-updates a web experience profile, by ID. In the JSON request body, specify a patch object, the path of the profile location to update, and a new value.</summary>
    public Task<PayPalResponse> PatchAsync(string id, List<Patch>? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.WebProfilesApi.Patch(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete web experience profile. Deletes a web experience profile, by ID.</summary>
    public Task<PayPalResponse> DeleteAsync(string id, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.WebProfilesApi.Delete(id, _transport.Headers(requestOptions), cancellationToken));
}
