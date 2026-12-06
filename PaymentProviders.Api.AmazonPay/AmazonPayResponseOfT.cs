namespace PaymentProviders.Api.AmazonPay;

/// <summary>The outcome of a Amazon Pay call that answers with a body.</summary>
public class AmazonPayResponse<T> : AmazonPayResponse
{
	/// <summary>The parsed body of a successful call; empty when Amazon Pay answered without one.</summary>
	public T? Value { get; set; }
}
