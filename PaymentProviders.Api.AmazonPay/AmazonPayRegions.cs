namespace PaymentProviders.Api.AmazonPay;

/// <summary>The regions of Amazon Pay. A merchant account belongs to one region, and each region has its own host.</summary>
public static class AmazonPayRegions
{
	/// <summary>Europe; the host is <c>pay-api.amazon.eu</c>.</summary>
	public const string Europe = "eu";

	/// <summary>Japan; the host is <c>pay-api.amazon.jp</c>.</summary>
	public const string Japan = "jp";

	/// <summary>North America; the host is <c>pay-api.amazon.com</c>.</summary>
	public const string NorthAmerica = "na";

	internal static string? Domain(string? region) => region?.ToLowerInvariant() switch
	{
		Europe => "eu",
		Japan => "jp",
		NorthAmerica => "com",
		_ => null
	};
}
