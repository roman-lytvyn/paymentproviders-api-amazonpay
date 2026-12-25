namespace PaymentProviders.Api.AmazonPay.Models;

/// <summary>The states of a Charge, as in <see cref="StatusDetails.State"/>.</summary>
public static class ChargeStates
{
	public const string AuthorizationInitiated = "AuthorizationInitiated";

	public const string Authorized = "Authorized";

	public const string CaptureInitiated = "CaptureInitiated";

	public const string Captured = "Captured";

	public const string Canceled = "Canceled";

	public const string Declined = "Declined";
}
