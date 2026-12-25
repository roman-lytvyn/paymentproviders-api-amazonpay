using System.Net;

namespace PaymentProviders.Api.AmazonPay;

/// <summary>The outcome of one Amazon Pay call. API errors are returned here, not thrown.</summary>
public partial class AmazonPayResponse
{
	public HttpStatusCode StatusCode { get; set; }

	/// <summary>The error Amazon Pay returned, when the call failed.</summary>
	public AmazonPayError? Error { get; set; }

	/// <summary>The <c>x-amz-pay-request-id</c> header of the answer, which Amazon Pay support asks for.</summary>
	public string? RequestId { get; set; }

	public bool IsSuccess => Error == null && (int)StatusCode >= 200 && (int)StatusCode < 300;
}
