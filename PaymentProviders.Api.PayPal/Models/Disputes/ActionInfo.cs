using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The extended properties for a evidence. Includes additional information such as the action for which the evidence was requested/submitted, and whether the evidence is mandatory.</summary>
public class ActionInfo
{
    /// <summary>The action for which the evidence was requested or submitted.</summary>
    /// <seealso cref="ActionInfoAction"/>
    [JsonProperty("action")]
    public string? Action { get; set; }

    /// <summary>The response option for the corresponding action. Possible values: Acknowledgement Types Accept Claim types .</summary>
    [JsonProperty("response_option")]
    public string? ResponseOption { get; set; }

    /// <summary>Indicates whether the evidence is mandatory for the corresponding action and response option.</summary>
    [JsonProperty("mandatory")]
    public bool? Mandatory { get; set; }
}
