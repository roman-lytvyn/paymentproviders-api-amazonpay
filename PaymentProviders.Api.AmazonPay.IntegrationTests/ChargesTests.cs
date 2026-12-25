using PaymentProviders.Api.AmazonPay.Models;

namespace PaymentProviders.Api.AmazonPay.IntegrationTests;

/// <summary>
/// The payments of a Charge Permission that a sandbox buyer approved, see <see cref="AmazonPayTestConfig.ChargePermissionId"/>.
/// Skipped without one.
/// </summary>
public class ChargesTests : TestsBase
{
	private static Price Amount(decimal amount) => new() { Amount = amount, CurrencyCode = Currency.Eur };

	[Test]
	public async Task ChargePermission_CanBeReadAndUpdated()
	{
		var id = RequireChargePermission();

		var read = Ok(await Api.ChargePermissions.GetAsync(id));
		Assert.That(read.ChargePermissionId, Is.EqualTo(id));
		Assert.That(read.StatusDetails!.State, Is.AnyOf(ChargePermissionStates.Chargeable, ChargePermissionStates.NonChargeable, ChargePermissionStates.Closed));

		var reference = Unique();
		var updated = Ok(await Api.ChargePermissions.UpdateAsync(id, new UpdateChargePermissionRequest
		{
			MerchantMetadata = new MerchantMetadata { MerchantReferenceId = reference }
		}));
		Assert.That(updated.MerchantMetadata!.MerchantReferenceId, Is.EqualTo(reference));
	}

	[Test]
	public async Task Charge_IsCreatedCapturedAndRefunded()
	{
		var id = RequireChargePermission();

		var created = Ok(await Api.Charges.CreateAsync(new CreateChargeRequest
		{
			ChargePermissionId = id,
			ChargeAmount = Amount(1.5m),
			CaptureNow = false,
			CanHandlePendingAuthorization = false,
			MerchantMetadata = new MerchantMetadata { MerchantReferenceId = Unique() }
		}));
		Assert.That(created.ChargeId, Is.Not.Null.And.Not.Empty);
		Assert.That(created.StatusDetails!.State, Is.AnyOf(ChargeStates.Authorized, ChargeStates.AuthorizationInitiated));

		var read = Ok(await Api.Charges.GetAsync(created.ChargeId!));
		Assert.That(read.ChargePermissionId, Is.EqualTo(id));

		var captured = Ok(await Api.Charges.CaptureAsync(created.ChargeId!, new CaptureChargeRequest { CaptureAmount = Amount(1.5m) }));
		Assert.That(captured.StatusDetails!.State, Is.AnyOf(ChargeStates.Captured, ChargeStates.CaptureInitiated));

		var refund = Ok(await Api.Refunds.CreateAsync(new CreateRefundRequest { ChargeId = created.ChargeId, RefundAmount = Amount(0.5m) }));
		Assert.That(refund.RefundId, Is.Not.Null.And.Not.Empty);
		Assert.That(refund.StatusDetails!.State, Is.AnyOf(RefundStates.RefundInitiated, RefundStates.Refunded));

		var refundRead = Ok(await Api.Refunds.GetAsync(refund.RefundId!));
		Assert.That(refundRead.ChargeId, Is.EqualTo(created.ChargeId));
	}

	[Test]
	public async Task Charge_CanBeCancelledBeforeItIsCaptured()
	{
		var id = RequireChargePermission();

		var created = Ok(await Api.Charges.CreateAsync(new CreateChargeRequest { ChargePermissionId = id, ChargeAmount = Amount(1m), CaptureNow = false }));
		var cancelled = Ok(await Api.Charges.CancelAsync(created.ChargeId!, new CancelChargeRequest { CancellationReason = "Order cancelled" }));

		Assert.That(cancelled.StatusDetails!.State, Is.EqualTo(ChargeStates.Canceled));
	}

	[Test]
	public async Task DeliveryTracker_IsAccepted()
	{
		var id = RequireChargePermission();

		var tracker = await Api.DeliveryTrackers.CreateAsync(new DeliveryTrackerRequest
		{
			ChargePermissionId = id,
			DeliveryDetails = new List<DeliveryDetail> { new() { TrackingNumber = "1Z0000000000000000", CarrierCode = "UPS" } }
		});

		Assert.That(tracker.IsSuccess, Is.True, Describe(tracker));
	}
}
