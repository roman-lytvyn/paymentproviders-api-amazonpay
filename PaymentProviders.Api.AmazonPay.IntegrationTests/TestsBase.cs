namespace PaymentProviders.Api.AmazonPay.IntegrationTests;

/// <summary>
/// Base of the integration tests, which call the Amazon Pay sandbox. They are skipped (not failed) when no sandbox
/// merchant is configured, see <see cref="AmazonPayTestConfig"/>.
/// </summary>
public abstract class TestsBase
{
	private static AmazonPayApiClient? _client;

	/// <summary>A client for the sandbox merchant whose requests are counted in the endpoint report.</summary>
	protected static AmazonPayApiClient Api
	{
		get
		{
			if (!AmazonPayTestConfig.IsComplete)
				Assert.Ignore("Set AMAZONPAY_PUBLIC_KEY_ID, AMAZONPAY_PRIVATE_KEY, AMAZONPAY_REGION and AMAZONPAY_STORE_ID (or AMAZONPAY_KEY_FILE) for a sandbox key to run the Amazon Pay integration tests.");

			return _client ??= new AmazonPayApiClient(new AmazonPayApiSettings
			{
				PublicKeyId = AmazonPayTestConfig.PublicKeyId,
				PrivateKey = AmazonPayTestConfig.PrivateKey,
				Region = AmazonPayTestConfig.Region,
				Environment = AmazonPayEnvironments.Sandbox
			}, innerHandler: new EndpointRecorder());
		}
	}

	/// <summary>The store the tests create checkouts for.</summary>
	protected static string StoreId => AmazonPayTestConfig.StoreId!;

	/// <summary>The Charge Permission of a sandbox buyer; the test is skipped without one.</summary>
	protected static string RequireChargePermission()
	{
		if (AmazonPayTestConfig.ChargePermissionId == null)
			Assert.Ignore("Set AMAZONPAY_CHARGE_PERMISSION_ID to a Charge Permission a sandbox buyer approved in a browser.");
		return AmazonPayTestConfig.ChargePermissionId!;
	}

	/// <summary>Fails the test unless Amazon Pay accepted the call, and returns what it answered with.</summary>
	protected static T Ok<T>(AmazonPayResponse<T> response)
	{
		Assert.That(response.IsSuccess, Is.True, Describe(response));
		Assert.That(response.Value, Is.Not.Null);
		return response.Value!;
	}

	/// <summary>Fails the test unless Amazon Pay refused the call with an error of the 4xx kind.</summary>
	protected static void Refused(AmazonPayResponse response)
	{
		Assert.That((int)response.StatusCode, Is.InRange(400, 499), Describe(response));
		Assert.That(response.Error, Is.Not.Null);
		Assert.That(response.Error!.ReasonCode, Is.Not.Null.And.Not.Empty, Describe(response));
	}

	/// <summary>The status, error and request ID of a response, for assertion messages.</summary>
	protected static string Describe(AmazonPayResponse response) =>
		$"{(int)response.StatusCode}: {response.Error} (request {response.RequestId})";

	/// <summary>A reference that is unique to a run, for fields Amazon Pay asks to be unique.</summary>
	protected static string Unique() => Guid.NewGuid().ToString("N");

	/// <summary>The time window of the last two days in the format Amazon Pay reports take.</summary>
	protected static (string Start, string End) RecentWindow() =>
		(DateTime.UtcNow.AddDays(-2).ToString("yyyyMMdd'T'HHmmss'Z'"), DateTime.UtcNow.AddMinutes(-5).ToString("yyyyMMdd'T'HHmmss'Z'"));
}
