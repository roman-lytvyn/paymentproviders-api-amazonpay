namespace PaymentProviders.Api.AmazonPay;

/// <summary>Options of a single call.</summary>
public class AmazonPayRequestOptions
{
	/// <summary>
	/// The idempotency key of a POST call: up to 32 characters of a-z, A-Z, 0-9, dash and underscore. Repeating a call with the same key
	/// returns the first result. A random key is used when it is not set.
	/// </summary>
	public string? IdempotencyKey { get; set; }

	/// <summary>The authorization token of the merchant a solution provider acts for.</summary>
	public string? AuthToken { get; set; }
}
