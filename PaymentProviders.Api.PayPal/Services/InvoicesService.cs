using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.PayPal.Models;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Services;

/// <summary>Invoices of the PayPal Invoicing API.</summary>
public sealed partial class InvoicesService
{
    private readonly PayPalTransport _transport;

    internal InvoicesService(PayPalTransport transport) => _transport = transport;

    /// <summary>List invoices. Lists invoices. To filter the invoices that appear in the response, you can specify one or more optional query parameters.</summary>
    public Task<PayPalResponse<Invoices>> ListAsync(InvoicesListOptions? options = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.List(PayPalQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create draft invoice. Creates a draft invoice. To move the invoice from a draft to payable state, you must send the invoice. In the JSON request body, include invoice details including merchant information. The <c>invoice</c> object must include an <c>items</c> array. Note: The merchant that you specify in an invoice must have a PayPal account in good standing. .</summary>
    public Task<PayPalResponse<Invoice>> CreateAsync(Invoice request, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Send invoice. Sends or schedules an invoice, by ID, to be sent to a customer. The action depends on the invoice issue date: If the invoice issue date is current or in the past, sends the invoice immediately. If the invoice issue date is in the future, schedules the invoice to be sent on that date. To suppress the merchant's email notification, set the <c>send_to_invoicer</c> body parameter to <c>false</c>. To send the invoice through a share link and not through PayPal, set the <c>send_to_recipient</c> parameter to <c>false</c> in the <c>notification</c> object. The <c>send_to_recipient</c> parameter does not apply to a future issue date because the invoice is scheduled to be sent through PayPal on that date. Notes: After you send an invoice, resending it has no effect. To send a notification for updates, update the invoice and set the <c>send_to_recipient</c> body parameter to <c>true</c>.</summary>
    public Task<PayPalResponse<LinkDescription>> SendAsync(string invoiceId, Notification? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.Send(invoiceId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Send invoice reminder. Sends a reminder to the payer about an invoice, by ID. In the JSON request body, include a <c>notification</c> object that defines the subject of the reminder and other details. Notes: API caller can send only 2 reminders in a day. .</summary>
    public Task<PayPalResponse> RemindAsync(string invoiceId, Notification? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.InvoicesApi.Remind(invoiceId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Cancel sent invoice. Cancels a sent invoice, by ID, and, optionally, sends a notification about the cancellation to the payer, merchant, and CC: emails.</summary>
    public Task<PayPalResponse> CancelAsync(string invoiceId, Notification request, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.InvoicesApi.Cancel(invoiceId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Record payment for invoice. Records a payment for the invoice. If no payment is due, the invoice is marked as <c>PAID</c>. Otherwise, the invoice is marked as <c>PARTIALLY PAID</c>.</summary>
    public Task<PayPalResponse<PaymentReference>> RecordPaymentAsync(string invoiceId, PaymentDetail request, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.RecordPayment(invoiceId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete external payment. Deletes an external payment, by invoice ID and transaction ID.</summary>
    public Task<PayPalResponse> DeletePaymentAsync(string invoiceId, string transactionId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.InvoicesApi.DeletePayment(invoiceId, transactionId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Record refund for invoice. Records a refund for the invoice. If all payments are refunded, the invoice is marked as <c>REFUNDED</c>. Otherwise, the invoice is marked as <c>PARTIALLY REFUNDED</c>.</summary>
    public Task<PayPalResponse<RefundReference>> RecordRefundAsync(string invoiceId, RefundDetail request, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.RecordRefund(invoiceId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete external refund. Deletes an external refund, by invoice ID and transaction ID.</summary>
    public Task<PayPalResponse> DeleteRefundAsync(string invoiceId, string transactionId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.InvoicesApi.DeleteRefund(invoiceId, transactionId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Generate invoice number. Generates the next invoice number that is available to the merchant. The next invoice number uses the prefix and suffix from the last invoice number and increments the number by one. For example, the next invoice number after <c>INVOICE-1234</c> is <c>INVOICE-1235</c>.</summary>
    public Task<PayPalResponse<InvoiceNumber>> GenerateNextNumberAsync(Fetchtype? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.GenerateNextNumber(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Show invoice details. Shows details for an invoice, by ID.</summary>
    public Task<PayPalResponse<Invoice>> GetAsync(string invoiceId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.Get(invoiceId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fully update invoice. Fully updates an invoice, by ID. In the JSON request body, include a complete <c>invoice</c> object. This call does not support partial updates. Notes: API caller can change/modify recipient only 2 times in 72 hours. .</summary>
    public Task<PayPalResponse<Invoice>> UpdateAsync(string invoiceId, Invoice request, InvoicesUpdateOptions? options = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.Update(invoiceId, request, PayPalQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete invoice. Deletes a draft or scheduled invoice, by ID. Deletes invoices in the draft or scheduled state only. For invoices that have already been sent, you can cancel the invoice. After you delete a draft or scheduled invoice, you can no longer use it or show its details. However, you can reuse its invoice number.</summary>
    public Task<PayPalResponse> DeleteAsync(string invoiceId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.InvoicesApi.Delete(invoiceId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Search for invoices. Searches for and lists invoices that match search criteria. If you pass multiple criteria, the response lists invoices that match all criteria.</summary>
    public Task<PayPalResponse<Invoices>> SearchAsync(SearchData? request = null, InvoicesSearchOptions? options = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.Search(request, PayPalQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieve the conditional rule details for an Invoice.</summary>
    public Task<PayPalResponse<ConditionalRule>> GetConditionalRuleAsync(string id, string conditionalRuleId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.GetConditionalRule(id, conditionalRuleId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Fully update conditional rule. Fully updates conditional rule for the invoice. In the JSON request body, include a complete <c>conditional rule</c> object. This call does not support partial updates.</summary>
    public Task<PayPalResponse<ConditionalRule>> UpdateConditionalRuleAsync(string id, string conditionalRuleId, ConditionalRule request, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.UpdateConditionalRule(id, conditionalRuleId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Delete the conditional rule details from the Invoice. Delete the conditional rule associated with a given Invoice ID and conditional rule ID.</summary>
    public Task<PayPalResponse> DeleteConditionalRuleAsync(string id, string conditionalRuleId, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.InvoicesApi.DeleteConditionalRule(id, conditionalRuleId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Retrieves all conditional rules for a given Invoice. Retrieves all conditional rules details for an Invoice. The response includes a list of conditional rules associated with the invoice, along with their details such as rule type, value, expiry terms etc.</summary>
    public Task<PayPalResponse<ConditionalRules>> ListConditionalRulesAsync(string id, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.ListConditionalRules(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Create conditional rules. This will create the conditional rules for the invoice.</summary>
    public Task<PayPalResponse<ConditionalRules>> CreateConditionalRulesAsync(string id, ConditionalRules? request = null, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.CreateConditionalRules(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Cancel auto reminders for an invoice. Cancels all scheduled automatic reminders for a specific invoice. This operation is permanent and cannot be reversed - once reminders are cancelled for an invoice, they cannot be re-enabled. The specified invoice will no longer receive automated reminder notifications, while other invoices continue to follow the active reminder configuration. This is typically used when a customer has requested no further reminders, payment arrangements have been made outside the system, or manual communication is preferred for sensitive situations.</summary>
    public Task<PayPalResponse> CancelRemindersAsync(string id, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendEmptyAsync(_transport.InvoicesApi.CancelReminders(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>List Connections. Lists connections to accounting platforms per merchant.</summary>
    public Task<PayPalResponse<Connections>> ListAccountingConnectionsAsync(PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.ListAccountingConnections(_transport.Headers(requestOptions), cancellationToken));

    /// <summary>List Connection Status for an Invoice. Lists connections to accounting platforms per invoice.</summary>
    public Task<PayPalResponse<InvoiceConnectionDetails>> GetAccountingConnectionsAsync(string id, PayPalRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.GetAccountingConnections(id, _transport.Headers(requestOptions), cancellationToken));
}
