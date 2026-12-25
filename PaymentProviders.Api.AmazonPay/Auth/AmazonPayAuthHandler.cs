using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.AmazonPay.Auth;

/// <summary>
/// Prepares every call for Amazon Pay: puts the environment into the path when the public key ID has no environment prefix, writes the body
/// without trailing decimals and empty objects, adds the headers the signature covers and the idempotency key of a POST call, and signs the request.
/// </summary>
internal sealed class AmazonPayAuthHandler : DelegatingHandler
{
	internal const string IdempotencyKeyHeader = "x-amz-pay-idempotency-key";

	internal const string AuthTokenHeader = "x-amz-pay-authtoken";

	private const string JsonType = "application/json";

	private readonly AmazonPayApiSettings _settings;

	private readonly AmazonPaySigner _signer;

	private readonly string? _environmentSegment;

	public AmazonPayAuthHandler(AmazonPayApiSettings settings, AmazonPaySigner signer, HttpMessageHandler inner) : base(inner)
	{
		_settings = settings;
		_signer = signer;
		_environmentSegment = HasEnvironmentPrefix(settings.PublicKeyId) ? null : settings.Environment.ToLowerInvariant();
	}

	internal static bool HasEnvironmentPrefix(string? publicKeyId) =>
		publicKeyId != null && (publicKeyId.StartsWith("LIVE", StringComparison.OrdinalIgnoreCase) || publicKeyId.StartsWith("SANDBOX", StringComparison.OrdinalIgnoreCase));

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		var uri = request.RequestUri!;
		var path = _environmentSegment == null ? uri.AbsolutePath : "/" + _environmentSegment + uri.AbsolutePath;
		request.RequestUri = new Uri(uri.GetLeftPart(UriPartial.Authority) + path + uri.Query);

		var body = "";
		if (request.Content != null)
		{
			var text = await request.Content.ReadAsStringAsync().ConfigureAwait(false);
			body = Normalize(text);
		}

		request.Content = new ByteArrayContent(Encoding.UTF8.GetBytes(body));
		request.Content.Headers.ContentType = new MediaTypeHeaderValue(JsonType);

		var signed = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			["accept"] = JsonType,
			["content-type"] = JsonType,
			["x-amz-pay-region"] = _settings.Region!.ToLowerInvariant(),
			["x-amz-pay-date"] = DateTime.UtcNow.ToString("yyyyMMdd'T'HHmmss'Z'", CultureInfo.InvariantCulture),
			["x-amz-pay-host"] = request.RequestUri.Host
		};
		foreach (var name in new[] { IdempotencyKeyHeader, AuthTokenHeader })
		{
			if (request.Headers.TryGetValues(name, out var values))
				signed[name] = values.First();
		}

		if (request.Method == HttpMethod.Post && !signed.ContainsKey(IdempotencyKeyHeader))
			signed[IdempotencyKeyHeader] = Guid.NewGuid().ToString("N");

		request.Headers.Accept.Clear();
		foreach (var pair in signed.Where(pair => pair.Key != "content-type"))
		{
			request.Headers.Remove(pair.Key);
			request.Headers.TryAddWithoutValidation(pair.Key, pair.Value);
		}

		var canonical = AmazonPaySigner.CanonicalRequest(request.Method.Method, Uri.UnescapeDataString(request.RequestUri.AbsolutePath), request.RequestUri.Query, signed, body);
		var signature = _signer.Sign(_signer.StringToSign(canonical));
		request.Headers.Remove("Authorization");
		request.Headers.TryAddWithoutValidation("Authorization", _signer.Authorization(_settings.PublicKeyId!, signed.Keys, signature));

		return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
	}

	/// <summary>The body as Amazon Pay expects it: whole numbers without decimals (a yen amount must not end in <c>.0</c>) and no empty objects.</summary>
	internal static string Normalize(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
			return "";

		JToken token;
		using (var reader = new JsonTextReader(new StringReader(text)) { FloatParseHandling = FloatParseHandling.Decimal, DateParseHandling = DateParseHandling.None })
			token = JToken.ReadFrom(reader);

		Visit(token);
		return token.ToString(Formatting.None);
	}

	private static void Visit(JToken token)
	{
		foreach (var child in token.Children().ToList())
		{
			Visit(child);
			if (child is JProperty { Value: JObject { Count: 0 } } empty)
				empty.Remove();
			else if (child is JProperty { Value: JValue { Type: JTokenType.Float } value } property && (decimal)value.Value! == Math.Truncate((decimal)value.Value!))
				property.Value = new JValue((long)(decimal)value.Value!);
		}
	}
}
