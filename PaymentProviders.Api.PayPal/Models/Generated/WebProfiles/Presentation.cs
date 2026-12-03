using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The style and presentation parameters.</summary>
public class Presentation
{
    /// <summary>A label that overrides the business name in the PayPal account on the PayPal pages. Character length and limitations: 127 single-byte alphanumeric characters.</summary>
    [JsonProperty("brand_name")]
    public string? BrandName { get; set; }

    /// <summary>A URL to the logo image. A valid media type is <c>.gif</c>, <c>.jpg</c>, or <c>.png</c>. The image's maximum width is 190 pixels and maximum height is 60 pixels. PayPal crops images that are larger. PayPal places your logo image at the top of the cart review area. PayPal recommends that you store the image on a secure (HTTPS) server. Otherwise, web browsers display a message that checkout pages contain non-secure items. Character length and limitations: 127 single-byte alphanumeric characters.</summary>
    [JsonProperty("logo_image")]
    public string? LogoImage { get; set; }

    /// <summary>The locale of pages that the PayPal payment experience displays. A valid value is <c>AU</c>, <c>AT</c>, <c>BE</c>, <c>BR</c>, <c>CA</c>, <c>CH</c>, <c>CN</c>, <c>DE</c>, <c>ES</c>, <c>GB</c>, <c>FR</c>, <c>IT</c>, <c>NL</c>, <c>PL</c>, <c>PT</c>, <c>RU</c>, or <c>US</c>. A 5-character code is also valid for languages in these countries: <c>da_DK</c>, <c>he_IL</c>, <c>id_ID</c>, <c>ja_JP</c>, <c>no_NO</c>, <c>pt_BR</c>, <c>ru_RU</c>, <c>sv_SE</c>, <c>th_TH</c>, <c>zh_CN</c>, <c>zh_HK</c>, or <c>zh_TW</c>.</summary>
    [JsonProperty("locale_code")]
    public string? LocaleCode { get; set; }
}
