using System.Security.Cryptography;
using PaymentProviders.Api.AmazonPay.Models;

namespace PaymentProviders.Api.AmazonPay.IntegrationTests;

public class ErrorsTests : TestsBase
{
	[Test]
	public async Task ARequestSignedWithAnotherKey_IsRefused()
	{
		_ = Api;
		using var rsa = RSA.Create(2048);
		var stranger = new AmazonPayApiClient(new AmazonPayApiSettings
		{
			PublicKeyId = AmazonPayTestConfig.PublicKeyId,
			PrivateKey = rsa.ExportPkcs8PrivateKeyPem(),
			Region = AmazonPayTestConfig.Region,
			Environment = AmazonPayEnvironments.Sandbox
		});

		var response = await stranger.CheckoutSessions.GetAsync("00000000-0000-0000-0000-000000000000");

		Assert.That((int)response.StatusCode, Is.AnyOf(401, 403), Describe(response));
		Assert.That(response.Error, Is.Not.Null);
	}

	[Test]
	public void TheButtonSignature_OfARequest_IsBase64OfASignature()
	{
		_ = Api;
		var request = new CreateCheckoutSessionRequest
		{
			StoreId = StoreId,
			WebCheckoutDetails = new WebCheckoutDetails { CheckoutReviewReturnUrl = "https://example.com/checkout/review" }
		};

		var signature = new AmazonPayApiClient(new AmazonPayApiSettings
		{
			PublicKeyId = AmazonPayTestConfig.PublicKeyId,
			PrivateKey = AmazonPayTestConfig.PrivateKey,
			Region = AmazonPayTestConfig.Region,
			Environment = AmazonPayEnvironments.Sandbox
		}).GenerateButtonSignature(request);

		Assert.That(Convert.FromBase64String(signature), Has.Length.GreaterThan(100));
	}
}
