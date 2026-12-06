namespace PaymentProviders.Api.AmazonPay.Models;

/// <summary>Configure OneTime, Recurring or PaymentMethodOnFile payment chargePermissionType</summary>
public static class ChargePermissionType
{
    public const string OneTime = "OneTime";

    public const string Recurring = "Recurring";

    public const string PaymentMethodOnFile = "PaymentMethodOnFile";
}
