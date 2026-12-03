using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>An array of merchant-created templates with associated details that include the emails, addresses, and phone numbers from the user's PayPal profile.</summary>
public class Templates
{
    /// <summary>An array of addresses in the user's PayPal profile.</summary>
    [JsonProperty("addresses")]
    public List<AddressPortable>? Addresses { get; set; }

    /// <summary>An array of emails in the user's PayPal profile.</summary>
    [JsonProperty("emails")]
    public string? Emails { get; set; }

    /// <summary>An array of phone numbers in the user's PayPal profile.</summary>
    [JsonProperty("phones")]
    public List<PhoneDetail>? Phones { get; set; }

    /// <summary>An array of details for each template. If <c>fields</c> is <c>none</c>, returns only the template name, ID, and default status.</summary>
    [JsonProperty("templates")]
    public List<Template>? TemplatesValue { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
