namespace PaymentProviders.Api.AmazonPay.Models;

/// <summary>The states of a Checkout Session, as in <see cref="StatusDetails.State"/>.</summary>
public static class CheckoutSessionStates
{
	public const string Open = "Open";

	public const string Canceled = "Canceled";

	public const string Completed = "Completed";
}

/// <summary>The states of a Charge Permission, as in <see cref="ChargePermissionStatusDetails.State"/>.</summary>
public static class ChargePermissionStates
{
	public const string Chargeable = "Chargeable";

	public const string NonChargeable = "NonChargeable";

	public const string Closed = "Closed";
}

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

/// <summary>The states of a Refund, as in <see cref="StatusDetails.State"/>.</summary>
public static class RefundStates
{
	public const string RefundInitiated = "RefundInitiated";

	public const string Refunded = "Refunded";

	public const string Declined = "Declined";
}
