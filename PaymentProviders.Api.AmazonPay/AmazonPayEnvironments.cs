namespace PaymentProviders.Api.AmazonPay;

/// <summary>The two Amazon Pay environments. Each one has its own keys.</summary>
public static class AmazonPayEnvironments
{
	/// <summary>The live environment; it moves real money.</summary>
	public const string Live = "live";

	/// <summary>The sandbox environment, for testing.</summary>
	public const string Sandbox = "sandbox";
}
