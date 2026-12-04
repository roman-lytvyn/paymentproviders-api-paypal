using Newtonsoft.Json;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>The flow configuration parameters.</summary>
public class FlowConfig
{
    /// <summary>The type of landing page to display on the PayPal site for user checkout. To use the non-PayPal account landing page, set to <c>Billing</c>. To use the PayPal account login landing page, set to <c>Login</c>.</summary>
    /// <seealso cref="FlowConfigLandingPageType"/>
    [JsonProperty("landing_page_type")]
    public string? LandingPageType { get; set; }

    /// <summary>The merchant site URL to display after a bank transfer payment. In Germany, valid only for the Giropay payment method or bank transfer payment method.</summary>
    [JsonProperty("bank_txn_pending_url")]
    public string? BankTxnPendingUrl { get; set; }

    /// <summary>Presents either the Continue or Pay Now checkout flow to the customer. Default is Continue, or <c>user_action=continue</c>. When you do not know the final payment amount, accept this default flow, which redirects the customer to the PayPal payment page with the Continue button. When the customer clicks Continue, the customer can change the payment amount. When you know the final payment amount, set <c>user_action=commit</c> to choose the Pay Now flow, which redirects the customer to the PayPal payment page with the Pay Now button. When the customer clicks Pay Now, the payment is processed immediately.</summary>
    [JsonProperty("user_action")]
    public string? UserAction { get; set; }

    /// <summary>The HTTP method to use to redirect the customer to a return URL. Value is <c>GET</c> or <c>POST</c>.</summary>
    /// <seealso cref="FlowConfigReturnUriHttpMethod"/>
    [JsonProperty("return_uri_http_method")]
    public string? ReturnUriHttpMethod { get; set; }
}
