using System.Net;
using System.Text.RegularExpressions;
using PaymentProviders.Api.AmazonPay.Auth;
using PaymentProviders.Api.AmazonPay.Models;

namespace PaymentProviders.Api.AmazonPay.UnitTests;

public class AuthTests
{
	[Test]
	public async Task AddsTheSignedHeaders()
	{
		var stub = new StubHandler();

		await stub.Client().CheckoutSessions.GetAsync("session-1");

		var request = stub.Requests.Single();
		TestClient.AssertSignedIn(request);
		Assert.That(request.RequestUri!.AbsolutePath, Is.EqualTo("/sandbox/v2/checkoutSessions/session-1"));
		Assert.That(request.Header("Authorization"), Does.Contain("SignedHeaders=accept;content-type;x-amz-pay-date;x-amz-pay-host;x-amz-pay-region, Signature="));
		Assert.That(request.Header(AmazonPayAuthHandler.IdempotencyKeyHeader), Is.Empty);
	}

	[Test]
	public async Task SignsTheRequestItSends()
	{
		var stub = new StubHandler();

		await stub.Client().Charges.CreateAsync(new CreateChargeRequest { ChargePermissionId = "S01-1", ChargeAmount = new Price { Amount = 10, CurrencyCode = "EUR" } });

		var request = stub.Requests.Single();
		var authorization = request.Header("Authorization");
		var signature = Regex.Match(authorization, "Signature=(.+)$").Groups[1].Value;
		var signed = new Dictionary<string, string>
		{
			["accept"] = "application/json",
			["content-type"] = "application/json",
			["x-amz-pay-date"] = request.Header("x-amz-pay-date"),
			["x-amz-pay-host"] = "pay-api.amazon.eu",
			["x-amz-pay-region"] = "eu",
			[AmazonPayAuthHandler.IdempotencyKeyHeader] = request.Header(AmazonPayAuthHandler.IdempotencyKeyHeader)
		};
		var signer = new AmazonPaySigner(TestClient.PrivateKey, AmazonPayAlgorithms.RsassaPssV2);
		var canonical = AmazonPaySigner.CanonicalRequest("POST", "/sandbox/v2/charges", "", signed, stub.Bodies.Single());

		Assert.That(TestClient.VerifySignature(signer.StringToSign(canonical), signature, 32), Is.True);
		Assert.That(authorization, Does.Contain("x-amz-pay-idempotency-key"));
	}

	[Test]
	public async Task AddsAnIdempotencyKeyToEveryPost()
	{
		var stub = new StubHandler();
		var client = stub.Client();

		await client.Charges.CreateAsync(new CreateChargeRequest());
		await client.Charges.CreateAsync(new CreateChargeRequest());

		var keys = stub.Requests.Select(request => request.Header(AmazonPayAuthHandler.IdempotencyKeyHeader)).ToList();
		Assert.That(keys, Has.All.Matches("^[0-9a-f]{32}$"));
		Assert.That(keys[0], Is.Not.EqualTo(keys[1]));
	}

	[Test]
	public async Task KeepsTheIdempotencyKeyAndTheAuthToken()
	{
		var stub = new StubHandler();

		await stub.Client().Charges.CreateAsync(new CreateChargeRequest(), new AmazonPayRequestOptions { IdempotencyKey = "key-1", AuthToken = "token-1" });

		var request = stub.Requests.Single();
		Assert.That(request.Header(AmazonPayAuthHandler.IdempotencyKeyHeader), Is.EqualTo("key-1"));
		Assert.That(request.Header(AmazonPayAuthHandler.AuthTokenHeader), Is.EqualTo("token-1"));
		Assert.That(request.Header("Authorization"), Does.Contain("x-amz-pay-authtoken"));
	}

	[TestCase(AmazonPayRegions.Europe, "pay-api.amazon.eu")]
	[TestCase(AmazonPayRegions.Japan, "pay-api.amazon.jp")]
	[TestCase(AmazonPayRegions.NorthAmerica, "pay-api.amazon.com")]
	public async Task ChoosesTheHostByRegion(string region, string host)
	{
		var stub = new StubHandler();

		await stub.Client(TestClient.Settings(region: region)).Charges.GetAsync("charge-1");

		Assert.That(stub.Requests.Single().RequestUri!.Host, Is.EqualTo(host));
		Assert.That(stub.Requests.Single().Header("x-amz-pay-host"), Is.EqualTo(host));
	}

	[Test]
	public async Task UsesTheLiveEnvironmentByDefault()
	{
		var stub = new StubHandler();
		var settings = new AmazonPayApiSettings { PublicKeyId = "KEY", PrivateKey = TestClient.PrivateKey, Region = AmazonPayRegions.Europe };

		await stub.Client(settings).Charges.GetAsync("charge-1");

		Assert.That(stub.Requests.Single().RequestUri!.AbsolutePath, Is.EqualTo("/live/v2/charges/charge-1"));
	}

	[TestCase("LIVE-ABC")]
	[TestCase("sandbox-abc")]
	public async Task LeavesTheEnvironmentOutWhenTheKeyIdHasAPrefix(string keyId)
	{
		var stub = new StubHandler();

		await stub.Client(TestClient.Settings(keyId)).Charges.GetAsync("charge-1");

		Assert.That(stub.Requests.Single().RequestUri!.AbsolutePath, Is.EqualTo("/v2/charges/charge-1"));
	}

	[Test]
	public async Task AcceptsAnRsaPrivateKey()
	{
		var stub = new StubHandler();
		var settings = TestClient.Settings();
		settings.PrivateKey = TestClient.RsaPrivateKey;

		await stub.Client(settings).Charges.GetAsync("charge-1");

		TestClient.AssertSignedIn(stub.Requests.Single());
	}

	[Test]
	public async Task SignsWithTheShorterSaltOfTheFirstAlgorithm()
	{
		var stub = new StubHandler();
		var settings = TestClient.Settings();
		settings.Algorithm = AmazonPayAlgorithms.RsassaPss;

		await stub.Client(settings).Charges.GetAsync("charge-1");

		Assert.That(stub.Requests.Single().Header("Authorization"), Does.StartWith("AMZN-PAY-RSASSA-PSS PublicKeyId="));
	}

	[Test]
	public async Task WritesWholeAmountsWithoutDecimalsAndDropsEmptyObjects()
	{
		var stub = new StubHandler();

		await stub.Client().Charges.CreateAsync(new CreateChargeRequest { ChargeAmount = new Price { Amount = 1500.0m, CurrencyCode = "JPY" }, MerchantMetadata = new MerchantMetadata() });

		Assert.That(stub.Bodies.Single(), Does.Contain("\"amount\":1500,").Or.Contain("\"amount\":1500}"));
		Assert.That(stub.Bodies.Single(), Does.Not.Contain("merchantMetadata"));
		Assert.That(stub.ContentTypes.Single(), Is.EqualTo("application/json"));
	}

	[Test]
	public async Task KeepsFractionalAmounts()
	{
		var stub = new StubHandler();

		await stub.Client().Charges.CreateAsync(new CreateChargeRequest { ChargeAmount = new Price { Amount = 12.50m, CurrencyCode = "EUR" } });

		Assert.That(stub.Bodies.Single(), Does.Contain("12.5"));
	}

	[Test]
	public void BuildsTheCanonicalRequest()
	{
		var headers = new Dictionary<string, string> { ["x-amz-pay-region"] = "eu", ["Accept"] = " application/json " };

		var canonical = AmazonPaySigner.CanonicalRequest("GET", "/live/v2/charges/a b", "z=2&a=1&a=0", headers, "");

		Assert.That(canonical, Is.EqualTo(
			"GET\n/live/v2/charges/a%20b\na=0&a=1&z=2\naccept:application/json\nx-amz-pay-region:eu\n\naccept;x-amz-pay-region\ne3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855"));
	}

	[Test]
	public void BuildsTheStringToSign()
	{
		var signer = new AmazonPaySigner(TestClient.PrivateKey, AmazonPayAlgorithms.RsassaPssV2);

		Assert.That(signer.StringToSign(""), Is.EqualTo("AMZN-PAY-RSASSA-PSS-V2\ne3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855"));
	}

	[Test]
	public void SignsTheButtonPayload()
	{
		var client = new StubHandler().Client();
		var payload = "{\"webCheckoutDetails\":{\"checkoutReviewReturnUrl\":\"https://example.com/review\"}}";

		var signature = client.GenerateButtonSignature(payload);

		var signer = new AmazonPaySigner(TestClient.PrivateKey, AmazonPayAlgorithms.RsassaPssV2);
		Assert.That(TestClient.VerifySignature(signer.StringToSign(payload), signature, 32), Is.True);
	}

	[Test]
	public void SignsTheButtonRequest()
	{
		var client = new StubHandler().Client();
		var request = new CreateCheckoutSessionRequest { WebCheckoutDetails = new WebCheckoutDetails { CheckoutReviewReturnUrl = "https://example.com/review" } };

		var signature = client.GenerateButtonSignature(request);

		var signer = new AmazonPaySigner(TestClient.PrivateKey, AmazonPayAlgorithms.RsassaPssV2);
		var payload = "{\"webCheckoutDetails\":{\"checkoutReviewReturnUrl\":\"https://example.com/review\"}}";
		Assert.That(TestClient.VerifySignature(signer.StringToSign(payload), signature, 32), Is.True);
	}

	[Test]
	public void RejectsBadSettings()
	{
		Assert.Throws<ArgumentException>(() => new StubHandler().Client(TestClient.Settings(publicKeyId: "")));
		Assert.Throws<ArgumentException>(() => new StubHandler().Client(TestClient.Settings(region: "xx")));
		Assert.Throws<ArgumentException>(() => new StubHandler().Client(TestClient.Settings(environment: "test")));
		Assert.Throws<ArgumentException>(() => new StubHandler().Client(new AmazonPayApiSettings { PublicKeyId = "K", Region = "eu", PrivateKey = "not a key" }));
		var settings = TestClient.Settings();
		settings.Algorithm = "other";
		Assert.Throws<ArgumentException>(() => new StubHandler().Client(settings));
	}
}
