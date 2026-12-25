using PaymentProviders.Api.AmazonPay.Models;

namespace PaymentProviders.Api.AmazonPay.IntegrationTests;

public class CheckoutSessionsTests : TestsBase
{
	private static CreateCheckoutSessionRequest NewSession() => new()
	{
		StoreId = StoreId,
		ChargePermissionType = ChargePermissionType.OneTime,
		WebCheckoutDetails = new WebCheckoutDetails { CheckoutReviewReturnUrl = "https://example.com/checkout/review" },
		MerchantMetadata = new MerchantMetadata { MerchantReferenceId = Unique(), MerchantStoreName = "Example Store" }
	};

	[Test]
	public async Task CreateGetUpdate_FollowTheLifeOfAnOpenSession()
	{
		var request = NewSession();
		var created = Ok(await Api.CheckoutSessions.CreateAsync(request));

		Assert.That(created.CheckoutSessionId, Is.Not.Null.And.Not.Empty);
		Assert.That(created.StatusDetails!.State, Is.EqualTo(CheckoutSessionStates.Open));
		Assert.That(created.WebCheckoutDetails!.AmazonPayRedirectUrl, Is.Not.Null.And.Not.Empty);
		Assert.That(created.ChargePermissionType, Is.EqualTo(ChargePermissionType.OneTime));
		Assert.That(created.MerchantMetadata!.MerchantReferenceId, Is.EqualTo(request.MerchantMetadata!.MerchantReferenceId));

		var read = Ok(await Api.CheckoutSessions.GetAsync(created.CheckoutSessionId!));
		Assert.That(read.CheckoutSessionId, Is.EqualTo(created.CheckoutSessionId));
		Assert.That(read.StoreId, Is.EqualTo(StoreId));

		var reference = Unique();
		var updated = Ok(await Api.CheckoutSessions.UpdateAsync(created.CheckoutSessionId!, new UpdateCheckoutSessionRequest
		{
			WebCheckoutDetails = new WebCheckoutDetails { CheckoutResultReturnUrl = "https://example.com/checkout/result" },
			PaymentDetails = new PaymentDetails
			{
				PaymentIntent = PaymentIntent.Confirm,
				ChargeAmount = new Price { Amount = 12.5m, CurrencyCode = Currency.Eur }
			},
			MerchantMetadata = new MerchantMetadata { MerchantReferenceId = reference, NoteToBuyer = "Thank you" }
		}));

		Assert.That(updated.StatusDetails!.State, Is.EqualTo(CheckoutSessionStates.Open));
		Assert.That(updated.MerchantMetadata!.MerchantReferenceId, Is.EqualTo(reference));
		Assert.That(updated.PaymentDetails!.ChargeAmount!.Amount, Is.EqualTo(12.5m));
	}

	[Test]
	public async Task Create_WithAnIdempotencyKey_ReturnsTheSameSessionWhenRepeated()
	{
		var request = NewSession();
		var options = new AmazonPayRequestOptions { IdempotencyKey = Unique() };

		var first = Ok(await Api.CheckoutSessions.CreateAsync(request, options));
		var second = Ok(await Api.CheckoutSessions.CreateAsync(request, options));

		Assert.That(second.CheckoutSessionId, Is.EqualTo(first.CheckoutSessionId));
	}

	[Test]
	public async Task CompleteAndFinalize_AreRefusedWhileTheBuyerHasNotApproved()
	{
		var created = Ok(await Api.CheckoutSessions.CreateAsync(NewSession()));
		var amount = new Price { Amount = 12.5m, CurrencyCode = Currency.Eur };

		Refused(await Api.CheckoutSessions.CompleteAsync(created.CheckoutSessionId!, new CompleteCheckoutSessionRequest { ChargeAmount = amount }));
		Refused(await Api.CheckoutSessions.FinalizeAsync(created.CheckoutSessionId!, new FinalizeCheckoutSessionRequest
		{
			PaymentIntent = PaymentIntent.Confirm,
			ChargeAmount = amount
		}));
	}

	[Test]
	public async Task Get_OfAnUnknownSession_IsRefused() =>
		Refused(await Api.CheckoutSessions.GetAsync("00000000-0000-0000-0000-000000000000"));

	[Test]
	public async Task Create_WithoutAStore_IsRefused() =>
		Refused(await Api.CheckoutSessions.CreateAsync(new CreateCheckoutSessionRequest()));
}
