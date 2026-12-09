using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.PayPal.Models;

/// <summary>Reads a PayPalEvent and puts its <c>resource</c> into the property for the kind named by <c>ResourceType</c>; a kind without a typed property is kept in <c>Other</c>.</summary>
internal sealed class PayPalEventConverter : JsonConverter<PayPalEvent>
{
    public override bool CanWrite => false;

    public override PayPalEvent? ReadJson(JsonReader reader, Type objectType, PayPalEvent? existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null)
            return null;

        var body = JObject.Load(reader);
        var result = new PayPalEvent
        {
            Id = body["id"]?.ToObject<string>(),
            CreateTime = body["create_time"]?.ToObject<string>(),
            ResourceType = body["resource_type"]?.ToObject<string>(),
            EventVersion = body["event_version"]?.ToObject<string>(),
            EventType = body["event_type"]?.ToObject<string>(),
            Summary = body["summary"]?.ToObject<string>(),
            ResourceVersion = body["resource_version"]?.ToObject<string>(),
            Links = body["links"]?.ToObject<List<LinkDescription>>(),
        };

        if (body["resource"] is not JObject resource)
            return result;

        switch (result.ResourceType)
        {
            case "authorization":
                result.Authorization = resource.ToObject<Authorization>();
                break;
            case "capture":
                result.Capture = resource.ToObject<Capture>();
                break;
            case "checkout-order":
                result.Order = resource.ToObject<Order>();
                break;
            case "dispute":
                result.Dispute = resource.ToObject<Dispute>();
                break;
            case "invoices":
                result.Invoice = resource.ToObject<Invoice>();
                break;
            case "payment_batch":
                result.PayoutBatch = resource.ToObject<PayoutBatch>();
                break;
            case "refund":
                result.Refund = resource.ToObject<Refund>();
                break;
            case "subscription":
                result.Subscription = resource.ToObject<Subscription>();
                break;
            default:
                result.Other = resource.ToObject<Dictionary<string, dynamic>>();
                break;
        }

        return result;
    }

    public override void WriteJson(JsonWriter writer, PayPalEvent? value, JsonSerializer serializer) =>
        throw new NotSupportedException();
}
