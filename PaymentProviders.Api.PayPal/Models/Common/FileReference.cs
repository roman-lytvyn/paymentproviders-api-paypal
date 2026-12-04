using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The file reference. Can be a file in PayPal MediaServ, PayPal DMS, or another custom store.</summary>
public class FileReference
{
    /// <summary>The ID of the referenced file.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The reference URL for the file.</summary>
    [JsonProperty("reference_url")]
    public string? ReferenceUrl { get; set; }

    /// <summary>The Internet Assigned Numbers Authority (IANA) media type of the file.</summary>
    [JsonProperty("content_type")]
    public string? ContentType { get; set; }

    /// <summary>The date and time when the file was created, in Internet date and time format.</summary>
    [JsonProperty("create_time")]
    public string? CreateTime { get; set; }

    /// <summary>The size of the file, in bytes.</summary>
    [JsonProperty("size")]
    public string? Size { get; set; }
}
