using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

public class PersonDocument
{
    /// <summary>The encrypted identifier for the document.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The document labels. A document could be classfied to multiple categories. For example, a bill document can be classfified as <c>BILL DOCUMENT</c> and <c>UTILITY DOCUMENT</c>.</summary>
    [JsonProperty("labels")]
    public List<string>? Labels { get; set; }

    /// <summary>The file name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The number for the document. It is the ID number if the document is <c>ID CARD</c>, the passport number if the document is <c>PASSPORT</c>, etc.</summary>
    [JsonProperty("identification_number")]
    public string? IdentificationNumber { get; set; }

    /// <summary>The issue date of the document.</summary>
    [JsonProperty("issue_date")]
    public string? IssueDate { get; set; }

    /// <summary>The expire data of the document.</summary>
    [JsonProperty("expiry_date")]
    public string? ExpiryDate { get; set; }

    /// <summary>The country code of the document.</summary>
    [JsonProperty("issuing_country_code")]
    public string? IssuingCountryCode { get; set; }

    /// <summary>The files contained in the document. For example, a document could be represented by a front page file and a back page file, etc.</summary>
    [JsonProperty("files")]
    public List<FileReference>? Files { get; set; }

    /// <summary>The HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }

    /// <summary>The actual type of the document. It could be <c>ID_CARD</c>, <c>PASSPORT</c>, etc.</summary>
    /// <seealso cref="PersonDocumentType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
