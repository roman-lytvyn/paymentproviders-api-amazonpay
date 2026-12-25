using Newtonsoft.Json;
using PaymentProviders.Api.AmazonPay.Webhooks;

namespace PaymentProviders.Api.AmazonPay.UnitTests;

public class WebhookTests
{
	private const string Envelope = "{\"Type\":\"Notification\",\"MessageId\":\"message-1\",\"Timestamp\":\"2024-01-01T10:10:10.000Z\",\"Message\":\"{\\\"NotificationId\\\":\\\"n-1\\\",\\\"NotificationType\\\":\\\"STATE_CHANGE\\\",\\\"NotificationVersion\\\":\\\"V2\\\",\\\"ObjectType\\\":\\\"CHARGE\\\",\\\"ObjectId\\\":\\\"S01-1-C1\\\",\\\"ChargePermissionId\\\":\\\"S01-1\\\",\\\"MerchantID\\\":\\\"MERCHANT1\\\"}\"}";

	private static AmazonPayNotification? Read(string? body) =>
		body == null ? null : JsonConvert.DeserializeObject<AmazonPayNotification>(body);

	[Test]
	public void ReadsTheEnvelope()
	{
		var notification = Read(Envelope)!;

		Assert.That(notification.Type, Is.EqualTo("Notification"));
		Assert.That(notification.MessageId, Is.EqualTo("message-1"));
		Assert.That(notification.MerchantId, Is.EqualTo("MERCHANT1"));
		Assert.That(notification.ObjectType, Is.EqualTo(AmazonPayNotificationObjectTypes.Charge));
		Assert.That(notification.ObjectId, Is.EqualTo("S01-1-C1"));
		Assert.That(notification.ChargePermissionId, Is.EqualTo("S01-1"));
		Assert.That(notification.NotificationType, Is.EqualTo(AmazonPayNotificationTypes.StateChange));
		Assert.That(notification.NotificationId, Is.EqualTo("n-1"));
		Assert.That(notification.NotificationVersion, Is.EqualTo("V2"));
		Assert.That((string?)notification.Body["MessageId"], Is.EqualTo("message-1"));
	}

	[Test]
	public void ReadsAMessageThatIsAnObject()
	{
		var notification = Read("{\"Message\":{\"ObjectType\":\"REFUND\",\"ObjectId\":\"S01-1-R1\"}}")!;

		Assert.That(notification.ObjectType, Is.EqualTo(AmazonPayNotificationObjectTypes.Refund));
		Assert.That(notification.ObjectId, Is.EqualTo("S01-1-R1"));
	}

	[TestCase(null)]
	[TestCase("")]
	[TestCase("[1,2]")]
	[TestCase("{\"Type\":\"SubscriptionConfirmation\"}")]
	[TestCase("{\"Message\":\"not json\"}")]
	public void RejectsABodyWithoutANotification(string? body) =>
		Assert.That(Read(body), Is.Null);
}
