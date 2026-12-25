namespace PaymentProviders.Api.AmazonPay.Models;

/// <summary>The buyer details that you're requesting access for.</summary>
public static class CheckoutSessionScope
{
    public const string Name = "Name";

    public const string Email = "Email";

    public const string PostalCode = "PostalCode";

    public const string ShippingAddress = "ShippingAddress";

    public const string PhoneNumber = "PhoneNumber";

    public const string BillingAddress = "BillingAddress";
}
