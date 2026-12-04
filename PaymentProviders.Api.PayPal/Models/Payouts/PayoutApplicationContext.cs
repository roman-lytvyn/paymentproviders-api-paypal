using System;
using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Metadata for Venmo transactions.</summary>
public class PayoutApplicationContext
{
    /// <summary>This attribute controls the privacy of a payout transaction in recipient’s feed. PUBLIC, FRIENDS_ONLY &amp; PRIVATE are the values that can be used. PUBLIC - The payment displays on the recipient's public Venmo feed. FRIENDS_ONLY - The payment displays only to the recipient's Venmo friends. PRIVATE - The payment displays only on the recipient's personal feed. Defaults to <c>PRIVATE</c> if left blank.</summary>
    [JsonProperty("social_feed_privacy")]
    public string? SocialFeedPrivacy { get; set; }

    /// <summary>Link to a Holler sticker. For Venmo recipients, the sticker displays with the payout message. The maximum URL length is 151.</summary>
    [Obsolete("Deprecated by PayPal.")]
    [JsonProperty("holler_url")]
    public string? HollerUrl { get; set; }

    /// <summary>Link to a logo that displays as the sender's profile image in the recipient's Venmo feed. Used to add or update the business profile image. Max image size: 1024 x 1024 pixels. The image should be square and maximum URL length is 2000.</summary>
    [JsonProperty("logo_url")]
    public string? LogoUrl { get; set; }
}
