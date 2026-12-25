using System.Net;
using System.Net.Http.Headers;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.AmazonPay.Auth;

namespace PaymentProviders.Api.AmazonPay.Transport;

internal sealed partial class AmazonPayTransport
{
	public IDictionary<string, string> Headers(AmazonPayRequestOptions? requestOptions)
	{
		var headers = new Dictionary<string, string>();
		if (!string.IsNullOrEmpty(requestOptions?.IdempotencyKey))
			headers[AmazonPayAuthHandler.IdempotencyKeyHeader] = requestOptions!.IdempotencyKey!;
		if (!string.IsNullOrEmpty(requestOptions?.AuthToken))
			headers[AmazonPayAuthHandler.AuthTokenHeader] = requestOptions!.AuthToken!;
		return headers;
	}

	static partial void Annotate(AmazonPayResponse response, HttpResponseHeaders headers)
	{
		if (headers.TryGetValues("x-amz-pay-request-id", out var values))
			response.RequestId = values.FirstOrDefault();
	}

	// { "reasonCode": "InvalidParameterValue", "message": "The value provided for [Parameter] is invalid." }
	private static AmazonPayError ParseError(string? body, HttpStatusCode status)
	{
		if (ReadObject(body) is JObject json)
		{
			var code = Value(json, "reasonCode");
			var message = Value(json, "message");
			if (code != null || message != null)
				return new AmazonPayError { ReasonCode = code, Message = message };
		}

		return Unreadable(string.IsNullOrWhiteSpace(body) ? status.ToString() : body!);
	}

	private static string? Value(JToken? json, string name) =>
		json?[name] is { Type: JTokenType.String } token ? token.ToString() : null;

	private static AmazonPayError Unreadable(string message) => new() { Text = message };
}
