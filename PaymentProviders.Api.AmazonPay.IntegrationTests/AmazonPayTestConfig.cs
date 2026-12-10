using System.Text;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.AmazonPay.IntegrationTests;

/// <summary>
/// Settings of the Amazon Pay sandbox merchant account the integration tests run against. Each value comes from an
/// environment variable, with a JSON key file as the fallback. The file is named by <c>AMAZONPAY_KEY_FILE</c>, or is
/// <c>key.json</c> in the working directory, and holds the members named in brackets:
/// <list type="bullet">
/// <item><c>AMAZONPAY_PUBLIC_KEY_ID</c> [<c>publicKeyId</c>] - the public key ID of the sandbox key pair.</item>
/// <item><c>AMAZONPAY_PRIVATE_KEY</c> [<c>privateKey</c>] - the private key as PEM text, or as the Base64 of that text
/// (<c>AMAZONPAY_PRIVATE_KEY_BASE64</c>), which fits a single-line masked CI/CD variable.</item>
/// <item><c>AMAZONPAY_REGION</c> [<c>region</c>] - <c>eu</c>, <c>na</c> or <c>jp</c>.</item>
/// <item><c>AMAZONPAY_STORE_ID</c> [<c>storeId</c>] - the store (Login with Amazon client ID) checkouts are created for.</item>
/// <item><c>AMAZONPAY_CHARGE_PERMISSION_ID</c> [<c>chargePermissionId</c>] - optional: a Charge Permission a sandbox buyer
/// approved in a browser. The tests of Charge Permissions, Charges, Refunds and Delivery Trackers need one and are skipped without it.</item>
/// <item><c>AMAZONPAY_IPN_CHANNEL</c> [<c>ipnChannel</c>] - optional: the channel of the webhook inbox that the merchant's
/// notification address in Seller Central points to, see <see cref="WebhookInbox"/>.</item>
/// </list>
/// Only keys of the sandbox are accepted: the tests skip when the key ID does not start with <c>SANDBOX</c> and the
/// environment is not confirmed with <c>AMAZONPAY_SANDBOX=true</c>.
/// </summary>
public static class AmazonPayTestConfig
{
	private static readonly Lazy<JObject?> KeyFile = new(ReadKeyFile);

	public static string? PublicKeyId => Read("AMAZONPAY_PUBLIC_KEY_ID", "publicKeyId");

	public static string? PrivateKey
	{
		get
		{
			var key = Read("AMAZONPAY_PRIVATE_KEY", "privateKey");
			if (key == null)
			{
				var encoded = Read("AMAZONPAY_PRIVATE_KEY_BASE64", null);
				return encoded == null ? null : Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
			}

			return key.Replace("\\n", "\n");
		}
	}

	public static string? Region => Read("AMAZONPAY_REGION", "region");

	public static string? StoreId => Read("AMAZONPAY_STORE_ID", "storeId");

	public static string? ChargePermissionId => Read("AMAZONPAY_CHARGE_PERMISSION_ID", "chargePermissionId");

	public static string? IpnChannel => Read("AMAZONPAY_IPN_CHANNEL", "ipnChannel");

	public static bool IsComplete => PublicKeyId != null && PrivateKey != null && Region != null && StoreId != null && IsSandbox;

	/// <summary>Whether the key belongs to the sandbox: its ID says so, or <c>AMAZONPAY_SANDBOX=true</c> confirms it.</summary>
	public static bool IsSandbox =>
		PublicKeyId?.StartsWith("SANDBOX", StringComparison.OrdinalIgnoreCase) == true ||
		string.Equals(Environment.GetEnvironmentVariable("AMAZONPAY_SANDBOX"), "true", StringComparison.OrdinalIgnoreCase);

	private static string? Read(string variable, string? member)
	{
		var value = Environment.GetEnvironmentVariable(variable);
		if (string.IsNullOrWhiteSpace(value) && member != null)
			value = (string?)KeyFile.Value?[member];
		return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
	}

	private static JObject? ReadKeyFile()
	{
		var path = Environment.GetEnvironmentVariable("AMAZONPAY_KEY_FILE");
		if (string.IsNullOrWhiteSpace(path))
			path = "key.json";
		return File.Exists(path) ? JObject.Parse(File.ReadAllText(path)) : null;
	}
}
