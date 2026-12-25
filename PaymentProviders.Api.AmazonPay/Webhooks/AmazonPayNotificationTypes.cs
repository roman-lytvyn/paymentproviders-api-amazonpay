using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Webhooks;

/// <summary>The kinds of change a notification reports.</summary>
public static class AmazonPayNotificationTypes
{
	public const string StateChange = "STATE_CHANGE";

	public const string AttributeChange = "ATTRIBUTE_CHANGE";
}
