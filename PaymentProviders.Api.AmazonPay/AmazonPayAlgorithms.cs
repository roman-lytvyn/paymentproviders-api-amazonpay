namespace PaymentProviders.Api.AmazonPay;

/// <summary>The signing algorithms of Amazon Pay.</summary>
public static class AmazonPayAlgorithms
{
	/// <summary>RSASSA-PSS with SHA-256 and a salt of 32 bytes.</summary>
	public const string RsassaPssV2 = "AMZN-PAY-RSASSA-PSS-V2";

	/// <summary>RSASSA-PSS with SHA-256 and a salt of 20 bytes.</summary>
	public const string RsassaPss = "AMZN-PAY-RSASSA-PSS";

	internal static int? SaltLength(string? algorithm) => algorithm switch
	{
		RsassaPssV2 => 32,
		RsassaPss => 20,
		_ => null
	};
}
