using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Webhooks;

/// <summary>
/// An Instant Payment Notification (IPN) that Amazon Pay posts to the endpoint configured for the merchant account. The request body is
/// an envelope whose <c>Message</c> member is a JSON text. A notification only says which object changed: make a GET call for that
/// object to read its state. Amazon Pay may send a notification more than once, so skip a <see cref="NotificationId"/> that was already handled.
/// Read it with <c>JsonConvert.DeserializeObject&lt;AmazonPayNotification&gt;(body)</c>.
/// </summary>
[JsonConverter(typeof(AmazonPayNotificationConverter))]
public class AmazonPayNotification
{
	/// <summary>The type of the envelope, such as <c>Notification</c>.</summary>
	public string? Type { get; set; }

	/// <summary>The id of the envelope.</summary>
	public string? MessageId { get; set; }

	/// <summary>The time the envelope was sent, as written in it.</summary>
	public string? Timestamp { get; set; }

	/// <summary>The merchant the notification belongs to.</summary>
	public string? MerchantId { get; set; }

	/// <summary>What changed, one of <see cref="AmazonPayNotificationObjectTypes"/>.</summary>
	public string? ObjectType { get; set; }

	/// <summary>The id of the Charge Permission, Charge, Refund or chargeback that changed.</summary>
	public string? ObjectId { get; set; }

	/// <summary>The id of the Charge Permission the object belongs to.</summary>
	public string? ChargePermissionId { get; set; }

	/// <summary>The kind of change, one of <see cref="AmazonPayNotificationTypes"/>.</summary>
	public string? NotificationType { get; set; }

	/// <summary>A generated id of the notification, used for tracking and to recognize a repeated notification.</summary>
	public string? NotificationId { get; set; }

	/// <summary>The version of the notification, such as <c>V2</c>.</summary>
	public string? NotificationVersion { get; set; }

	/// <summary>The body as received.</summary>
	public Dictionary<string, dynamic> Body { get; set; } = new();
}

/// <summary>The kinds of object a notification is about.</summary>
public static class AmazonPayNotificationObjectTypes
{
	public const string ChargePermission = "CHARGE_PERMISSION";

	public const string Charge = "CHARGE";

	public const string Refund = "REFUND";

	public const string Chargeback = "CHARGEBACK";
}

/// <summary>The kinds of change a notification reports.</summary>
public static class AmazonPayNotificationTypes
{
	public const string StateChange = "STATE_CHANGE";

	public const string AttributeChange = "ATTRIBUTE_CHANGE";
}
