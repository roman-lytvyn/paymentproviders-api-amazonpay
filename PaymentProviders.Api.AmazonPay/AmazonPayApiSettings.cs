namespace PaymentProviders.Api.AmazonPay;

/// <summary>Connection settings of an <see cref="AmazonPayApiClient"/>.</summary>
public class AmazonPayApiSettings
{
	/// <summary>The public key ID of the key pair registered with Amazon Pay. A key ID that starts with <c>LIVE</c> or <c>SANDBOX</c> also selects the environment.</summary>
	public string? PublicKeyId { get; set; }

	/// <summary>The private key of the key pair as PEM text, in the PKCS #8 (<c>BEGIN PRIVATE KEY</c>) or the RSA (<c>BEGIN RSA PRIVATE KEY</c>) format.</summary>
	public string? PrivateKey { get; set; }

	/// <summary>The region of the merchant account, one of <see cref="AmazonPayRegions"/>.</summary>
	public string? Region { get; set; }

	/// <summary>
	/// The environment, <see cref="AmazonPayEnvironments.Live"/> or <see cref="AmazonPayEnvironments.Sandbox"/>. It is used when
	/// <see cref="PublicKeyId"/> has no <c>LIVE</c> or <c>SANDBOX</c> prefix. Live when not set.
	/// </summary>
	public string Environment { get; set; } = AmazonPayEnvironments.Live;

	/// <summary>The signing algorithm, one of <see cref="AmazonPayAlgorithms"/>. <see cref="AmazonPayAlgorithms.RsassaPssV2"/> when not set.</summary>
	public string Algorithm { get; set; } = AmazonPayAlgorithms.RsassaPssV2;

	/// <summary>How long to wait for an answer. When not set, the <see cref="System.Net.Http.HttpClient"/> default of 100 seconds applies.</summary>
	public TimeSpan? Timeout { get; set; }
}
