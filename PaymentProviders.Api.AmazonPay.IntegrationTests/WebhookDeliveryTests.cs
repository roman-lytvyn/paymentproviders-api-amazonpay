using Newtonsoft.Json;
using PaymentProviders.Api.AmazonPay.Models;
using PaymentProviders.Api.AmazonPay.Webhooks;

namespace PaymentProviders.Api.AmazonPay.IntegrationTests;

/// <summary>
/// Real notifications Amazon Pay sends for payments on the Charge Permission of <see cref="AmazonPayTestConfig.ChargePermissionId"/>.
/// The notification address of the merchant is set in Seller Central, so it has to be <c>{WEBHOOK_INBOX_URL}/{AMAZONPAY_IPN_CHANNEL}</c>;
/// see <see cref="WebhookInbox"/>. Skipped when the inbox, the channel or the Charge Permission is missing.
/// </summary>
public class WebhookDeliveryTests : TestsBase
{
	private static readonly TimeSpan Delivery = TimeSpan.FromMinutes(5);

	private static readonly HashSet<string> Delivered = new();

	private WebhookInbox _inbox = null!;

	[SetUp]
	public async Task Listen()
	{
		if (!WebhookInbox.IsConfigured || AmazonPayTestConfig.IpnChannel == null)
			Assert.Ignore("Set WEBHOOK_INBOX_URL, WEBHOOK_INBOX_TOKEN and AMAZONPAY_IPN_CHANNEL (the channel the merchant's notification address points to) to receive real deliveries.");
		RequireChargePermission();
		_ = Api;
		_inbox = await WebhookInbox.ConnectToChannelAsync(AmazonPayTestConfig.IpnChannel!);
	}

	[TearDown]
	public async Task Stop()
	{
		if (_inbox != null)
			await _inbox.DisposeAsync();
	}

	[Test]
	public async Task Charge_NotifiesItsState()
	{
		var charge = Ok(await Api.Charges.CreateAsync(new CreateChargeRequest
		{
			ChargePermissionId = RequireChargePermission(),
			ChargeAmount = new Price { Amount = 1m, CurrencyCode = Currency.Eur },
			CaptureNow = true
		}));

		var notification = await Receive(AmazonPayNotificationObjectTypes.Charge, charge.ChargeId!);

		Assert.That(notification.ChargePermissionId, Is.EqualTo(RequireChargePermission()));
		Assert.That(notification.NotificationType, Is.AnyOf(AmazonPayNotificationTypes.StateChange, AmazonPayNotificationTypes.AttributeChange));
		// The notification is not signed, so the object itself is the source of its state.
		var read = Ok(await Api.Charges.GetAsync(notification.ObjectId!));
		Assert.That(read.StatusDetails!.State, Is.Not.Null);
	}

	[Test]
	public async Task Refund_NotifiesItsState()
	{
		var charge = Ok(await Api.Charges.CreateAsync(new CreateChargeRequest
		{
			ChargePermissionId = RequireChargePermission(),
			ChargeAmount = new Price { Amount = 1m, CurrencyCode = Currency.Eur },
			CaptureNow = true
		}));
		var refund = Ok(await Api.Refunds.CreateAsync(new CreateRefundRequest { ChargeId = charge.ChargeId, RefundAmount = new Price { Amount = 1m, CurrencyCode = Currency.Eur } }));

		var notification = await Receive(AmazonPayNotificationObjectTypes.Refund, refund.RefundId!);

		var read = Ok(await Api.Refunds.GetAsync(notification.ObjectId!));
		Assert.That(read.StatusDetails!.State, Is.Not.Null);
	}

	/// <summary>Every object type is either delivered for real or listed with a reason, and never both.</summary>
	[OneTimeTearDown]
	public void EveryObjectType_IsDeliveredOrLimited()
	{
		Assert.Multiple(() =>
		{
			foreach (var type in WebhookLimits.LibraryObjectTypes())
			{
				var limited = WebhookLimits.Reasons.ContainsKey(type);
				var delivered = Delivered.Contains(type);
				Assert.That(limited || delivered, Is.True, $"{type} is neither delivered nor listed in WebhookLimits.");
				Assert.That(limited && delivered, Is.False, $"{type} was delivered although WebhookLimits lists it.");
			}
		});
	}

	private async Task<AmazonPayNotification> Receive(string objectType, string objectId)
	{
		var delivery = await _inbox.WaitForAsync(candidate =>
		{
			var read = TryRead(candidate.Text);
			return read?.ObjectType == objectType && read.ObjectId == objectId;
		}, Delivery, $"{objectType} {objectId}");

		Delivered.Add(objectType);
		return TryRead(delivery.Text)!;
	}

	private static AmazonPayNotification? TryRead(string body)
	{
		try
		{
			return JsonConvert.DeserializeObject<AmazonPayNotification>(body);
		}
		catch (JsonException)
		{
			return null;
		}
	}
}
