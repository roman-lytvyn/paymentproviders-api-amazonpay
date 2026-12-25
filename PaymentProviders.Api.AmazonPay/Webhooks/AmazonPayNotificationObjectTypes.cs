using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Webhooks;

/// <summary>The kinds of object a notification is about.</summary>
public static class AmazonPayNotificationObjectTypes
{
	public const string ChargePermission = "CHARGE_PERMISSION";

	public const string Charge = "CHARGE";

	public const string Refund = "REFUND";

	public const string Chargeback = "CHARGEBACK";
}
