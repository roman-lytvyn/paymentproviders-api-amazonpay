namespace PaymentProviders.Api.AmazonPay.Models;

/// <summary>The states of a Checkout Session, as in <see cref="StatusDetails.State"/>.</summary>
public static class CheckoutSessionStates
{
	public const string Open = "Open";

	public const string Canceled = "Canceled";

	public const string Completed = "Completed";
}
