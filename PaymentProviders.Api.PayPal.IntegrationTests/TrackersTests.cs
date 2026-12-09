using System.Net;
using PaymentProviders.Api.PayPal.Models;

namespace PaymentProviders.Api.PayPal.IntegrationTests;

/// <summary>Shipment tracking takes the tracking permission of the application.</summary>
public class TrackersTests : TestsBase
{
	private const string Transaction = "MISSING123456";
	private const string Tracker = Transaction + "-TRACK1";

	[Test]
	public async Task TrackingIsRefusedWithoutThePermission()
	{
		var tracker = new TrackingTracker { TransactionId = Transaction, TrackingNumber = "TRACK1", Status = "SHIPPED", Carrier = ShipmentCarrier.Ups };
		var trackers = new TrackerCollection { Trackers = new List<TrackingTracker> { tracker } };

		Forbidden(await Client.Trackers.CreateAsync(trackers));
		Forbidden(await Client.Trackers.CreateBatchAsync(trackers));
		Forbidden(await Client.Trackers.ListAsync(Transaction));
		Forbidden(await Client.Trackers.GetAsync(Tracker));
		Forbidden(await Client.Trackers.UpdateAsync(Tracker, tracker));
	}

	private static void Forbidden(PayPalResponse response) => Refused(response, HttpStatusCode.Forbidden);
}
