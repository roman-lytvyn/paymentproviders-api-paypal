using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>A customer- or merchant-posted message for the dispute.</summary>
public class Message
{
    /// <summary>Indicates whether the customer, merchant, or dispute arbiter posted the message.</summary>
    /// <seealso cref="MessagePostedBy"/>
    [JsonProperty("posted_by")]
    public string? PostedBy { get; set; }

    /// <summary>The date and time when the message was posted, in Internet date and time format.</summary>
    [JsonProperty("time_posted")]
    public string? TimePosted { get; set; }

    /// <summary>The message text.</summary>
    [JsonProperty("content")]
    public string? Content { get; set; }

    /// <summary>An array of metadata for the documents which contains any additional info about the message posted.</summary>
    [JsonProperty("documents")]
    public List<Document>? Documents { get; set; }
}
