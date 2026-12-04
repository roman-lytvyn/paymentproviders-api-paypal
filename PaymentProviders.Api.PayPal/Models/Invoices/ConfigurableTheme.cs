using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The theme configuration that defines the visual appearance of the invoice buyer experience and email. Pass an empty object to use the default theme.</summary>
public class ConfigurableTheme
{
    /// <summary>The primary color chosen by the merchant for branding the invoice buyer experience and email. Accepts a hex color code in #RGB or #RRGGBB format.</summary>
    [JsonProperty("primary_color")]
    public string? PrimaryColor { get; set; }
}
