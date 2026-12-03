using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>Recurring invoices of the PayPal Invoicing API.</summary>
public sealed partial class RecurringInvoicesService
{
    private readonly PayPalTransport _transport;

    internal RecurringInvoicesService(PayPalTransport transport) => _transport = transport;

    /// <summary>Create a recurring invoice series. Recurring invoices series that automatically generates and sends invoices to customers on a scheduled basis. The series includes the invoice template, billing frequency, payment terms, recipient information, line items and other invoice configuration. Once activated, invoices are sent according to the configured schedule until the series expires or is cancelled.</summary>
    public Task<PayPalResponse<RecurringSeries>> CreateAsync(RecurringSeries request, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecurringInvoicesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Get recurring invoice series details. Get details for a recurring invoice series by ID.</summary>
    public Task<PayPalResponse<RecurringSeries>> GetAsync(string id, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecurringInvoicesApi.Get(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Update recurring invoice series details. Update recurring invoice series details by ID.</summary>
    public Task<PayPalResponse<RecurringSeries>> UpdateAsync(string id, RecurringSeries request, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecurringInvoicesApi.Update(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete recurring invoice series. Delete recurring invoice series by ID.</summary>
    public Task<PayPalResponse> DeleteAsync(string id, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.RecurringInvoicesApi.Delete(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Activate recurring invoice series. Activate recurring invoice series by ID, Once activated system will start sending invoices based on the schedule.</summary>
    public Task<PayPalResponse> ActivateAsync(string id, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.RecurringInvoicesApi.Activate(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Cancel an active recurring invoice series. Cancel recurring invoice series by ID.</summary>
    public Task<PayPalResponse> CancelAsync(string id, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.RecurringInvoicesApi.Cancel(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieves all conditional rules for a given recurring invoice. Retrieves all conditional rule details for a recurring invoice. The response includes a list of conditional rules associated with the series, along with their details such as rule type, value, expiry terms etc. <c>EARLY_PAYMENT_DISCOUNT</c> and <c>AUTO_CANCEL</c> rules are supported at the series level.</summary>
    public Task<PayPalResponse<RecurringConditionalRulesList>> ListConditionalRulesAsync(string id, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecurringInvoicesApi.ListConditionalRules(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create conditional rules for a recurring invoice. Creates one or more conditional pricing rules on a recurring invoice. <c>EARLY_PAYMENT_DISCOUNT</c> and <c>AUTO_CANCEL</c> rules are supported at the series level. Rules must use a relative <c>rule_expiry_condition</c>; <c>SPECIFIC_DATE</c> is not supported since there is no absolute issue or due date at the series level.</summary>
    public Task<PayPalResponse<RecurringConditionalRulesList>> CreateConditionalRulesAsync(string id, RecurringConditionalRulesList request, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecurringInvoicesApi.CreateConditionalRules(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve a conditional rule for a recurring invoice. Retrieve a specific conditional rule associated with a recurring invoice, by conditional rule ID.</summary>
    public Task<PayPalResponse<RecurringConditionalRule>> GetConditionalRuleAsync(string id, string conditionalRuleId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecurringInvoicesApi.GetConditionalRule(id, conditionalRuleId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fully update a conditional rule for a recurring invoice. Fully updates a conditional rule for a recurring invoice. In the JSON request body, include a complete <c>conditional rule</c> object. This call does not support partial updates. <c>EARLY_PAYMENT_DISCOUNT</c> and <c>AUTO_CANCEL</c> rules are supported. Updates only affect future invoices generated after the update; already-generated invoices retain their existing materialized rules.</summary>
    public Task<PayPalResponse<RecurringConditionalRule>> UpdateConditionalRuleAsync(string id, string conditionalRuleId, RecurringConditionalRule request, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecurringInvoicesApi.UpdateConditionalRule(id, conditionalRuleId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete a conditional rule from a recurring invoice. Deletes a conditional rule associated with a given recurring invoice ID and conditional rule ID.</summary>
    public Task<PayPalResponse> DeleteConditionalRuleAsync(string id, string conditionalRuleId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.RecurringInvoicesApi.DeleteConditionalRule(id, conditionalRuleId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Search recurring invoices series. Endpoint to search recurring invoice series based on search criteria. Note: Users are able to search only for the past 3 years.</summary>
    public Task<PayPalResponse<MultipleRecurringSeries>> SearchAsync(RecurringSeriesSearchData? request = null, RecurringInvoicesSearchOptions? options = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RecurringInvoicesApi.Search(request, PayPalQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
