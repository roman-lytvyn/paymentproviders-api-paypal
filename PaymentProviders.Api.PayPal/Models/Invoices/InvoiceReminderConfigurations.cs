using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>List of invoice reminder configurations.</summary>
public class InvoiceReminderConfigurations
{
    /// <summary>An array of invoice auto reminder configurations.</summary>
    [JsonProperty("configurations")]
    public List<InvoiceReminderConfiguration>? Configurations { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
