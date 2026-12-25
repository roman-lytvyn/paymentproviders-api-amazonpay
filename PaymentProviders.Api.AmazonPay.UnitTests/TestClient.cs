using System.Security.Cryptography;

namespace PaymentProviders.Api.AmazonPay.UnitTests;

public static class TestClient
{
	public const string PublicKeyId = "ABC123DEF456";

	private static readonly RSA Rsa = RSA.Create(2048);

	public static string PrivateKey { get; } = Rsa.ExportPkcs8PrivateKeyPem();

	public static string RsaPrivateKey { get; } = Rsa.ExportRSAPrivateKeyPem();

	public static AmazonPayApiSettings Settings(string publicKeyId = PublicKeyId, string region = AmazonPayRegions.Europe, string environment = AmazonPayEnvironments.Sandbox) =>
		new() { PublicKeyId = publicKeyId, PrivateKey = PrivateKey, Region = region, Environment = environment };

	public static AmazonPayApiClient Client(this StubHandler stub, AmazonPayApiSettings? settings = null) =>
		new(settings ?? Settings(), innerHandler: stub);

	public static string Header(this HttpRequestMessage request, string name) =>
		request.Headers.TryGetValues(name, out var values) ? string.Join(",", values) : "";

	public static bool VerifySignature(string stringToSign, string signature, int saltLength) =>
		Rsa.VerifyData(System.Text.Encoding.UTF8.GetBytes(stringToSign), Convert.FromBase64String(signature), HashAlgorithmName.SHA256, RSASignaturePadding.Pss);

	public static void AssertSignedIn(HttpRequestMessage request)
	{
		Assert.That(request.RequestUri!.Host, Is.EqualTo("pay-api.amazon.eu"));
		Assert.That(request.Header("Authorization"), Does.StartWith($"AMZN-PAY-RSASSA-PSS-V2 PublicKeyId={PublicKeyId}, SignedHeaders="));
		Assert.That(request.Header("x-amz-pay-region"), Is.EqualTo("eu"));
		Assert.That(request.Header("x-amz-pay-host"), Is.EqualTo("pay-api.amazon.eu"));
		Assert.That(request.Header("x-amz-pay-date"), Does.Match("^\\d{8}T\\d{6}Z$"));
	}
}
