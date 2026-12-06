namespace PaymentProviders.Api.AmazonPay.Models;

/// <summary>The processing status of the report.</summary>
public static class ProcessingStatus
{
    public const string InProgress = "IN_PROGRESS";

    public const string Completed = "COMPLETED";

    public const string Failed = "FAILED";
}
