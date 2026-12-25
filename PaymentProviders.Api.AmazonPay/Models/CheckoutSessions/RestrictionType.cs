namespace PaymentProviders.Api.AmazonPay.Models;

/// <summary>Specifies whether addresses that match restrictions configuration should or should not be restricted. Supported values: Allowed / NotAllowed.</summary>
public static class RestrictionType
{
    public const string Allowed = "Allowed";

    public const string NotAllowed = "NotAllowed";
}
