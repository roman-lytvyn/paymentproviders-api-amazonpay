using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.AmazonPay.Webhooks;

/// <summary>
/// An Instant Payment Notification (IPN) that Amazon Pay posts to the endpoint configured for the merchant account. The request body is
/// an envelope whose <c>Message</c> member is a JSON text. A notification only says which object changed: make a GET call for that
/// object to read its state. Amazon Pay may send a notification more than once, so skip a <see cref="NotificationId"/> that was already handled.
/// </summary>
public class AmazonPayNotification
{
	/// <summary>The type of the envelope, such as <c>Notification</c>.</summary>
	public string? Type { get; private set; }

	/// <summary>The id of the envelope.</summary>
	public string? MessageId { get; private set; }

	/// <summary>The time the envelope was sent, as written in it.</summary>
	public string? Timestamp { get; private set; }

	/// <summary>The merchant the notification belongs to.</summary>
	public string? MerchantId { get; private set; }

	/// <summary>What changed, one of <see cref="AmazonPayNotificationObjectTypes"/>.</summary>
	public string? ObjectType { get; private set; }

	/// <summary>The id of the Charge Permission, Charge, Refund or chargeback that changed.</summary>
	public string? ObjectId { get; private set; }

	/// <summary>The id of the Charge Permission the object belongs to.</summary>
	public string? ChargePermissionId { get; private set; }

	/// <summary>The kind of change, one of <see cref="AmazonPayNotificationTypes"/>.</summary>
	public string? NotificationType { get; private set; }

	/// <summary>A generated id of the notification, used for tracking and to recognize a repeated notification.</summary>
	public string? NotificationId { get; private set; }

	/// <summary>The version of the notification, such as <c>V2</c>.</summary>
	public string? NotificationVersion { get; private set; }

	/// <summary>The body as received.</summary>
	public Dictionary<string, dynamic> Body { get; private set; } = new();

	/// <summary>Reads the body of a notification.</summary>
	/// <param name="body">The raw request body.</param>
	/// <returns>The notification, or <c>null</c> when the body is not a JSON object or has no notification in it.</returns>
	public static AmazonPayNotification? Parse(string? body)
	{
		var envelope = ReadObject(body);
		if (envelope == null)
			return null;

		var message = envelope["Message"] is { Type: JTokenType.String } text ? ReadObject((string?)text) : envelope["Message"] as JObject ?? (envelope["ObjectType"] != null ? envelope : null);
		if (message == null)
			return null;

		return new AmazonPayNotification
		{
			Body = envelope.ToObject<Dictionary<string, dynamic>>()!,
			Type = (string?)envelope["Type"],
			MessageId = (string?)envelope["MessageId"],
			Timestamp = (string?)envelope["Timestamp"],
			MerchantId = (string?)message["MerchantID"],
			ObjectType = (string?)message["ObjectType"],
			ObjectId = (string?)message["ObjectId"],
			ChargePermissionId = (string?)message["ChargePermissionId"],
			NotificationType = (string?)message["NotificationType"],
			NotificationId = (string?)message["NotificationId"],
			NotificationVersion = (string?)message["NotificationVersion"]
		};
	}

	private static JObject? ReadObject(string? body)
	{
		try
		{
			return string.IsNullOrWhiteSpace(body) ? null : JsonConvert.DeserializeObject<JObject>(body!, new JsonSerializerSettings { DateParseHandling = DateParseHandling.None });
		}
		catch (JsonException)
		{
			return null;
		}
	}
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
