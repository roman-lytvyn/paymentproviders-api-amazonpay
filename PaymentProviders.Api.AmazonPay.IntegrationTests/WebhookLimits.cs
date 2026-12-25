using System.Reflection;
using PaymentProviders.Api.AmazonPay.Webhooks;

namespace PaymentProviders.Api.AmazonPay.IntegrationTests;

/// <summary>
/// The object types of <see cref="AmazonPayNotificationObjectTypes"/> no test can have delivered by the sandbox, each
/// with the reason. A notification follows a payment a buyer approved in a browser, so none is triggered by the API alone;
/// those that follow a Charge Permission set in <see cref="AmazonPayTestConfig.ChargePermissionId"/> are delivered for
/// real, see <see cref="WebhookDeliveryTests"/>.
/// </summary>
public static class WebhookLimits
{
	private const string NeedsAddress = "Amazon Pay sends notifications only to the address set in Seller Central, which the API does not offer; set AMAZONPAY_IPN_CHANNEL and AMAZONPAY_CHARGE_PERMISSION_ID.";

	public static IReadOnlyDictionary<string, string> Reasons { get; } = Build();

	private static Dictionary<string, string> Build()
	{
		var reasons = new Dictionary<string, string>
		{
			[AmazonPayNotificationObjectTypes.Chargeback] = "Amazon Pay raises a chargeback itself, after a buyer disputed a captured Charge; no call can cause one."
		};

		if (AmazonPayTestConfig.IpnChannel == null || AmazonPayTestConfig.ChargePermissionId == null)
			foreach (var type in new[] { AmazonPayNotificationObjectTypes.Charge, AmazonPayNotificationObjectTypes.ChargePermission, AmazonPayNotificationObjectTypes.Refund })
				reasons[type] = NeedsAddress;

		return reasons;
	}

	/// <summary>Every object type constant of the library, so that a new one cannot be left out of the reasons.</summary>
	public static IEnumerable<string> LibraryObjectTypes() =>
		typeof(AmazonPayNotificationObjectTypes).GetFields(BindingFlags.Public | BindingFlags.Static).Select(field => (string)field.GetRawConstantValue()!);
}
