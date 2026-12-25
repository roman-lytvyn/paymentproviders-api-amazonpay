namespace PaymentProviders.Api.AmazonPay.Models;

/// <summary>Gets or sets the payment intent.</summary>
public static class PaymentIntent
{
    public const string Confirm = "Confirm";

    public const string Authorize = "Authorize";

    public const string AuthorizeWithCapture = "AuthorizeWithCapture";
}
