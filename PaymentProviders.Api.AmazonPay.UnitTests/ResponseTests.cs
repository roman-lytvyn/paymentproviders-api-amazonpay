using System.Net;

namespace PaymentProviders.Api.AmazonPay.UnitTests;

public class ResponseTests
{
	[Test]
	public async Task ReadsTheAnswer()
	{
		var stub = new StubHandler(_ =>
		{
			var response = StubHandler.Json(HttpStatusCode.OK, "{\"chargeId\":\"S01-1-C1\",\"chargeAmount\":{\"amount\":\"10.00\",\"currencyCode\":\"EUR\"},\"creationTimestamp\":\"20240101T101010Z\"}");
			response.Headers.Add("x-amz-pay-request-id", "request-1");
			return response;
		});

		var result = await stub.Client().Charges.GetAsync("S01-1-C1");

		Assert.That(result.IsSuccess, Is.True);
		Assert.That(result.RequestId, Is.EqualTo("request-1"));
		Assert.That(result.Value!.ChargeId, Is.EqualTo("S01-1-C1"));
		Assert.That(result.Value.ChargeAmount!.Amount, Is.EqualTo(10m));
		Assert.That(result.Value.CreationTimestamp, Is.EqualTo("20240101T101010Z"));
	}

	[Test]
	public async Task ReadsTheErrorDocument()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.BadRequest, "{\"reasonCode\":\"InvalidParameterValue\",\"message\":\"chargeAmount is invalid\"}"));

		var result = await stub.Client().Charges.GetAsync("charge-1");

		Assert.That(result.IsSuccess, Is.False);
		Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
		Assert.That(result.Error!.ReasonCode, Is.EqualTo("InvalidParameterValue"));
		Assert.That(result.Error.Message, Is.EqualTo("chargeAmount is invalid"));
		Assert.That(result.Error.ToString(), Is.EqualTo("InvalidParameterValue: chargeAmount is invalid"));
	}

	[Test]
	public async Task KeepsATextThatIsNotAnErrorDocument()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.BadGateway, "upstream failure"));

		var result = await stub.Client().Charges.GetAsync("charge-1");

		Assert.That(result.Error!.Text, Is.EqualTo("upstream failure"));
	}

	[Test]
	public async Task NamesTheStatusOfAnEmptyError()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.Unauthorized, ""));

		var result = await stub.Client().Charges.GetAsync("charge-1");

		Assert.That(result.Error!.Text, Is.EqualTo("Unauthorized"));
	}

	[Test]
	public async Task ReportsAnUnreadableAnswer()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.OK, "[1,2]"));

		var result = await stub.Client().Charges.GetAsync("charge-1");

		Assert.That(result.IsSuccess, Is.False);
		Assert.That(result.Error, Is.Not.Null);
	}
}
