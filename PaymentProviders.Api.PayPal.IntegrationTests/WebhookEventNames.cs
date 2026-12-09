using System.Reflection;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Every event type PayPal offers for webhooks, taken from <see cref="PayPalEventTypes"/>.</summary>
public static class WebhookEventNames
{
	public static readonly string[] All = typeof(PayPalEventTypes)
		.GetFields(BindingFlags.Public | BindingFlags.Static)
		.Where(field => field.IsLiteral)
		.Select(field => (string)field.GetRawConstantValue()!)
		.ToArray();
}
