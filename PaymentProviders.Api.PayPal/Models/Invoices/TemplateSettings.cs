using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The template settings. Sets a template as the default template or edit template.</summary>
public class TemplateSettings
{
    /// <summary>The template item headers display preference.</summary>
    [JsonProperty("template_item_settings")]
    public List<TemplateItemSetting>? TemplateItemSettings { get; set; }

    /// <summary>The template subtotal headers display preference.</summary>
    [JsonProperty("template_subtotal_settings")]
    public List<TemplateSubtotalSetting>? TemplateSubtotalSettings { get; set; }

    /// <summary>The template invoice details settings for order, project, and service details.</summary>
    [JsonProperty("template_details_settings")]
    public List<TemplateDetailsSetting>? TemplateDetailsSettings { get; set; }

    /// <summary>The template policy and agreement settings for terms, cancellation, and return policies.</summary>
    [JsonProperty("template_policy_and_agreement_settings")]
    public List<TemplatePolicyAndAgreementSetting>? TemplatePolicyAndAgreementSettings { get; set; }

    /// <summary>The template additional fields that define display preferences for references, attachments, and memos.</summary>
    [JsonProperty("template_additional_settings")]
    public List<TemplateAdditionalSetting>? TemplateAdditionalSettings { get; set; }
}
