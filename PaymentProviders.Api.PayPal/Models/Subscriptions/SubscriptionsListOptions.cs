using System.Collections.Generic;
using PaymentProviders.Api.PayPal.Transport;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Optional query parameters of <c>Subscriptions.ListAsync</c>.</summary>
public class SubscriptionsListOptions
{
    /// <summary>Filters the response by list of plan IDs. Filter supports upto <c>70</c> plan IDs. URLs should not exceed a length of <c>2000</c> characters.</summary>
    public string? PlanIds { get; set; }

    /// <summary>Filters the response by list of subscription statuses.</summary>
    public string? Statuses { get; set; }

    /// <summary>Filters the response by subscription creation start time for a range of subscriptions.</summary>
    public string? CreatedAfter { get; set; }

    /// <summary>Filters the response by subscription creation end time for a range of subscriptions.</summary>
    public string? CreatedBefore { get; set; }

    /// <summary>Filters the response by status update start time for a range of subscriptions.</summary>
    public string? StatusUpdatedBefore { get; set; }

    /// <summary>Filters the response by status update end time for a range of subscriptions.</summary>
    public string? StatusUpdatedAfter { get; set; }

    /// <summary>Filter the response using complex expressions that could use comparison operators like ge, gt, le, lt and logical operators such as 'and' and 'or'.</summary>
    public string? Filter { get; set; }

    /// <summary>The number of items to return in the response.</summary>
    public int? PageSize { get; set; }

    /// <summary>A non-zero integer which is the start index of the entire list of items to return in the response. The combination of <c>page=1</c> and <c>page_size=20</c> returns the first 20 items. The combination of <c>page=2</c> and <c>page_size=20</c> returns the next 20 items.</summary>
    public int? Page { get; set; }

    internal IDictionary<string, string> ToQuery() =>
        PayPalQuery.From(null)
            .Add("plan_ids", PlanIds)
            .Add("statuses", Statuses)
            .Add("created_after", CreatedAfter)
            .Add("created_before", CreatedBefore)
            .Add("status_updated_before", StatusUpdatedBefore)
            .Add("status_updated_after", StatusUpdatedAfter)
            .Add("filter", Filter)
            .Add("page_size", PageSize)
            .Add("page", Page)
            .Values;
}
