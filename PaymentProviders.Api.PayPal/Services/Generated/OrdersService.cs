using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>Operations of the PayPal Orders API.</summary>
public sealed partial class OrdersService
{
    private readonly PayPalTransport _transport;

    internal OrdersService(PayPalTransport transport) => _transport = transport;

    /// <summary>Create order. Creates an order. Merchants and partners can add Level 2 and 3 data to payments to reduce risk and payment processing costs. For more information about processing payments, see checkout or multiparty checkout. Note: For error handling and troubleshooting, see Orders v2 errors.</summary>
    public Task<PayPalResponse<Order>> CreateAsync(OrderRequest request, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Show order details. Shows details for an order, by ID. Note: For error handling and troubleshooting, see Orders v2 errors.</summary>
    public Task<PayPalResponse<Order>> GetAsync(string id, OrdersGetOptions? options = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.Get(id, PayPalQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update order. Updates an order with a <c>CREATED</c> or <c>APPROVED</c> status. You cannot update an order with the <c>COMPLETED</c> status. To make an update, you must provide a <c>reference_id</c>. If you omit this value with an order that contains only one purchase unit, PayPal sets the value to <c>default</c> which enables you to use the path: <c>\"/purchase_units/@reference_id=='default'/{attribute-or-object}\"</c>. Merchants and partners can add Level 2 and 3 data to payments to reduce risk and payment processing costs. For more information about processing payments, see checkout or multiparty checkout. Note: For error handling and troubleshooting, see Orders v2 errors. Patchable attributes or objects: Attribute Op Notes <c>intent</c> replace <c>payer</c> replace, add Using replace op for <c>payer</c> will replace the whole <c>payer</c> object with the value sent in request. <c>purchase_units</c> replace, add <c>purchase_units[].custom_id</c> replace, add, remove <c>purchase_units[].description</c> replace, add, remove <c>purchase_units[].payee.email</c> replace <c>purchase_units[].shipping.name</c> replace, add <c>purchase_units[].shipping.email_address</c> replace, add <c>purchase_units[].shipping.phone_number</c> replace, add <c>purchase_units[].shipping.options</c> replace, add <c>purchase_units[].shipping.address</c> replace, add <c>purchase_units[].shipping.type</c> replace, add <c>purchase_units[].soft_descriptor</c> replace, remove <c>purchase_units[].amount</c> replace <c>purchase_units[].items</c> replace, add, remove <c>purchase_units[].invoice_id</c> replace, add, remove <c>purchase_units[].payment_instruction</c> replace <c>purchase_units[].payment_instruction.disbursement_mode</c> replace By default, <c>disbursement_mode</c> is <c>INSTANT</c>. <c>purchase_units[].payment_instruction.payee_receivable_fx_rate_id</c> replace, add, remove <c>purchase_units[].payment_instruction.platform_fees</c> replace, add, remove <c>purchase_units[].supplementary_data.airline</c> replace, add, remove <c>purchase_units[].supplementary_data.card</c> replace, add, remove <c>application_context.client_configuration</c> replace, add</summary>
    public Task<PayPalResponse> PatchAsync(string id, List<Patch>? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.OrdersApi.Patch(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Confirm the Order. Payer confirms their intent to pay for the the Order with the given payment source.</summary>
    public Task<PayPalResponse<Order>> ConfirmPaymentSourceAsync(string id, ConfirmOrderRequest? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.ConfirmPaymentSource(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Authorize payment for order. Authorizes payment for an order. To successfully authorize payment for an order, the buyer must first approve the order or a valid payment_source must be provided in the request. A buyer can approve the order upon being redirected to the rel:approve URL that was returned in the HATEOAS links in the create order response. Note: For error handling and troubleshooting, see Orders v2 errors.</summary>
    public Task<PayPalResponse<OrderAuthorizeResponse>> AuthorizeAsync(string id, OrderAuthorizeRequest? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.Authorize(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Capture payment for order. Captures payment for an order. To successfully capture payment for an order, the buyer must first approve the order or a valid payment_source must be provided in the request. A buyer can approve the order upon being redirected to the rel:approve URL that was returned in the HATEOAS links in the create order response. Note: For error handling and troubleshooting, see Orders v2 errors.</summary>
    public Task<PayPalResponse<Order>> CaptureAsync(string id, OrderCaptureRequest? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.Capture(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Add tracking information for an Order. Adds tracking information for an Order.</summary>
    public Task<PayPalResponse<Order>> AddTrackingAsync(string id, OrderTrackerRequest request, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.AddTracking(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update or cancel tracking information for an order. Updates or cancels the tracking information for a PayPal order, by ID. Updatable attributes or objects: Attribute Op Notes <c>items</c> replace Using replace op for <c>items</c> will replace the entire <c>items</c> object with the value sent in request. <c>notify_payer</c> replace, add <c>status</c> replace Only patching status to CANCELLED is currently supported.</summary>
    public Task<PayPalResponse> UpdateTrackingAsync(string id, string trackerId, List<Patch>? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.OrdersApi.UpdateTracking(id, trackerId, request, _transport.Headers(requestOptions), cancellationToken));
}
