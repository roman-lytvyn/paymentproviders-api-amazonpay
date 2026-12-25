using System.Net.Http.Headers;
using Newtonsoft.Json;
using PaymentProviders.Api.AmazonPay.Auth;
using PaymentProviders.Api.AmazonPay.Models;
using PaymentProviders.Api.AmazonPay.Transport;
using PaymentProviders.Api.Core;

namespace PaymentProviders.Api.AmazonPay;

/// <summary>
/// Entry point of the Amazon Pay API. Each area is a property with its operations; every call
/// returns an <see cref="AmazonPayResponse{T}"/> and never throws for API errors. Create it once and share it.
/// </summary>
public sealed partial class AmazonPayApiClient
{
	private readonly AmazonPaySigner _signer;

	/// <summary>Creates the client.</summary>
	/// <param name="settings">Public key ID, private key, region and client options.</param>
	/// <param name="logger">Receives every request and response, including the signature.</param>
	/// <param name="innerHandler">Handler that performs the requests; a new <see cref="HttpClientHandler"/> when omitted.</param>
	public AmazonPayApiClient(AmazonPayApiSettings settings, IApiLogger? logger = null, HttpMessageHandler? innerHandler = null)
	{
		if (settings == null)
			throw new ArgumentNullException(nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.PublicKeyId))
			throw new ArgumentException("PublicKeyId is required.", nameof(settings));
		var domain = AmazonPayRegions.Domain(settings.Region);
		if (domain == null)
			throw new ArgumentException("Region must be one of AmazonPayRegions.", nameof(settings));
		if (!AmazonPayAuthHandler.HasEnvironmentPrefix(settings.PublicKeyId) &&
			!string.Equals(settings.Environment, AmazonPayEnvironments.Live, StringComparison.OrdinalIgnoreCase) &&
			!string.Equals(settings.Environment, AmazonPayEnvironments.Sandbox, StringComparison.OrdinalIgnoreCase))
			throw new ArgumentException("Environment must be live or sandbox.", nameof(settings));
		if (AmazonPayAlgorithms.SaltLength(settings.Algorithm) == null)
			throw new ArgumentException("Algorithm must be one of AmazonPayAlgorithms.", nameof(settings));
		if (!AmazonPaySigner.IsValid(settings.PrivateKey))
			throw new ArgumentException("PrivateKey must be an RSA private key in PEM format.", nameof(settings));

		_signer = new AmazonPaySigner(settings.PrivateKey!, settings.Algorithm);
		HttpMessageHandler transportHandler = new AmazonPayAuthHandler(settings, _signer, innerHandler ?? new HttpClientHandler());
		var handler = logger != null ? new HttpLoggingHandler(logger, transportHandler) : transportHandler;
		var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://pay-api.amazon." + domain) };
		httpClient.DefaultRequestHeaders.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue("PaymentProviders.Api.AmazonPay", typeof(AmazonPayApiClient).Assembly.GetName().Version?.ToString(3)));
		httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
		if (settings.Timeout != null)
			httpClient.Timeout = settings.Timeout.Value;

		CreateServices(new AmazonPayTransport(settings, _ => httpClient));
	}

	/// <summary>Creates a client for the live environment.</summary>
	/// <param name="publicKeyId">The public key ID.</param>
	/// <param name="privateKey">The private key as PEM text.</param>
	/// <param name="region">The region of the merchant account, one of <see cref="AmazonPayRegions"/>.</param>
	public static AmazonPayApiClient Create(string publicKeyId, string privateKey, string region) =>
		new(new AmazonPayApiSettings { PublicKeyId = publicKeyId, PrivateKey = privateKey, Region = region });

	/// <summary>Creates a client for the sandbox environment.</summary>
	/// <param name="publicKeyId">The public key ID.</param>
	/// <param name="privateKey">The private key as PEM text.</param>
	/// <param name="region">The region of the merchant account, one of <see cref="AmazonPayRegions"/>.</param>
	public static AmazonPayApiClient CreateSandbox(string publicKeyId, string privateKey, string region) =>
		new(new AmazonPayApiSettings { PublicKeyId = publicKeyId, PrivateKey = privateKey, Region = region, Environment = AmazonPayEnvironments.Sandbox });

	/// <summary>
	/// Signs the payload of the Amazon Pay button (the JSON of the create-checkout-session request or the sign-in request) for the
	/// <c>signature</c> parameter of the button. The text is signed as it is given, so pass the same JSON the button receives.
	/// </summary>
	/// <param name="payload">The JSON payload of the button.</param>
	public string GenerateButtonSignature(string payload) =>
		_signer.Sign(_signer.StringToSign(payload));

	/// <summary>Signs the payload of the Amazon Pay button for a create-checkout-session request; the request is written to JSON the way calls are sent.</summary>
	/// <param name="request">The request the button starts the checkout with.</param>
	public string GenerateButtonSignature(CreateCheckoutSessionRequest request) =>
		GenerateButtonSignature(AmazonPayAuthHandler.Normalize(JsonConvert.SerializeObject(request, AmazonPayTransport.JsonSettings)));
}
