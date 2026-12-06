namespace PaymentProviders.Api.AmazonPay;

/// <summary>The error Amazon Pay returned.</summary>
public class AmazonPayError
{
	/// <summary>The reason code, such as <c>InvalidParameterValue</c> or <c>InvalidRequestSignature</c>.</summary>
	public string? ReasonCode { get; set; }

	/// <summary>The error message.</summary>
	public string? Message { get; set; }

	/// <summary>The text of the answer when it is not an error document.</summary>
	public string? Text { get; set; }

	public override string ToString() => string.Join(": ",
		new[] { ReasonCode, Message ?? Text }.Where(text => !string.IsNullOrEmpty(text)));
}
