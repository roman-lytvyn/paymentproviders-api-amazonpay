using Newtonsoft.Json;
using PaymentProviders.Api.AmazonPay.Transport;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.AmazonPay.Webhooks;

/// <summary>
/// Reads the envelope of an Instant Payment Notification. The <c>Message</c> member of the envelope is a JSON text, or an object,
/// or the envelope itself carries the notification members. A body without a notification reads as <c>null</c>.
/// </summary>
internal sealed class AmazonPayNotificationConverter : JsonConverter<AmazonPayNotification>
{
	public override bool CanWrite => false;

	public override void WriteJson(JsonWriter writer, AmazonPayNotification? value, JsonSerializer serializer) =>
		throw new NotSupportedException();

	public override AmazonPayNotification? ReadJson(JsonReader reader, Type objectType, AmazonPayNotification? existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		if (reader.TokenType != JsonToken.StartObject)
		{
			reader.Skip();
			return null;
		}

		reader.DateParseHandling = DateParseHandling.None;
		var envelope = JObject.Load(reader);

		var message = envelope["Message"] is { Type: JTokenType.String } text ? ReadObject((string?)text) : envelope["Message"] as JObject ?? (envelope["ObjectType"] != null ? envelope : null);
		if (message == null)
			return null;

		return new AmazonPayNotification
		{
			Body = FreeFormMapConverter.From(envelope) ?? new Dictionary<string, string>(),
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

	private static JObject? ReadObject(string? text)
	{
		try
		{
			return string.IsNullOrWhiteSpace(text) ? null : JsonConvert.DeserializeObject<JObject>(text!, new JsonSerializerSettings { DateParseHandling = DateParseHandling.None });
		}
		catch (JsonException)
		{
			return null;
		}
	}
}
