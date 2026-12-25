namespace PaymentProviders.Api.AmazonPay.Models;

/// <summary>The states of a Charge Permission, as in <see cref="ChargePermissionStatusDetails.State"/>.</summary>
public static class ChargePermissionStates
{
	public const string Chargeable = "Chargeable";

	public const string NonChargeable = "NonChargeable";

	public const string Closed = "Closed";
}
