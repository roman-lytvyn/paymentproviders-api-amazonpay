namespace PaymentProviders.Api.AmazonPay.Models;

/// <summary>The states of a Refund, as in <see cref="StatusDetails.State"/>.</summary>
public static class RefundStates
{
	public const string RefundInitiated = "RefundInitiated";

	public const string Refunded = "Refunded";

	public const string Declined = "Declined";
}
