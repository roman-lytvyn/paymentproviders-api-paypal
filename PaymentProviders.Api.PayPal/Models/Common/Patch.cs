using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The JSON patch object to apply partial updates to resources.</summary>
public class Patch
{
    /// <summary>The operation.</summary>
    /// <seealso cref="PatchOp"/>
    [JsonProperty("op")]
    public string? Op { get; set; }

    /// <summary>The JSON Pointer to the target document location at which to complete the operation.</summary>
    [JsonProperty("path")]
    public string? Path { get; set; }

    /// <summary>The value to apply. The <c>remove</c>, <c>copy</c>, and <c>move</c> operations do not require a value. Since JSON Patch allows any type for <c>value</c>, the <c>type</c> property is not specified.</summary>
    [JsonProperty("value")]
    public dynamic? Value { get; set; }

    /// <summary>The JSON Pointer to the target document location from which to move the value. Required for the <c>move</c> operation.</summary>
    [JsonProperty("from")]
    public string? From { get; set; }
}
