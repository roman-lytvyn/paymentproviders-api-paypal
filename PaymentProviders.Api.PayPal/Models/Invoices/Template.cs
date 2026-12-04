using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The template with invoice details to load with all captured fields.</summary>
public class Template
{
    /// <summary>The ID of the template.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The template name. Note: The template name must be unique.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The detailed description of the template.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Indicates whether this template is the default template. A invoicer can have one default template.</summary>
    [JsonProperty("default_template")]
    public bool? DefaultTemplate { get; set; }

    /// <summary>The template details. Includes invoicer business information, invoice recipients, items, and configuration.</summary>
    [JsonProperty("template_info")]
    public TemplateInfo? TemplateInfo { get; set; }

    /// <summary>The template settings. Describes which fields to show or hide when you create an invoice.</summary>
    [JsonProperty("settings")]
    public TemplateSettings? Settings { get; set; }

    /// <summary>The unit of measure for the template. Value is quantity, hours, or amount.</summary>
    /// <seealso cref="UnitOfMeasure"/>
    [JsonProperty("unit_of_measure")]
    public string? UnitOfMeasure { get; set; }

    /// <summary>Indicates whether this template is a invoicer-created custom template. The system generates non-custom templates.</summary>
    [JsonProperty("standard_template")]
    public bool? StandardTemplate { get; set; }

    /// <summary>An array of request-related HATEOAS links.</summary>
    [JsonProperty("links")]
    public List<LinkDescription>? Links { get; set; }
}
