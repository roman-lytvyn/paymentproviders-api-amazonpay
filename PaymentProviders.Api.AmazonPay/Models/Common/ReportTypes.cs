namespace PaymentProviders.Api.AmazonPay.Models;

/// <summary>Type of report to be created.</summary>
public static class ReportTypes
{
    public const string GetFlatFileOffamazonpaymentsSettlementData = "_GET_FLAT_FILE_OFFAMAZONPAYMENTS_SETTLEMENT_DATA_";

    public const string GetFlatFileOffamazonpaymentsSandboxSettlementData = "_GET_FLAT_FILE_OFFAMAZONPAYMENTS_SANDBOX_SETTLEMENT_DATA_";

    public const string GetFlatFileOffamazonpaymentsOrderReferenceData = "_GET_FLAT_FILE_OFFAMAZONPAYMENTS_ORDER_REFERENCE_DATA_";

    public const string GetFlatFileOffamazonpaymentsBillingAgreementData = "_GET_FLAT_FILE_OFFAMAZONPAYMENTS_BILLING_AGREEMENT_DATA_";

    public const string GetFlatFileOffamazonpaymentsAuthorizationData = "_GET_FLAT_FILE_OFFAMAZONPAYMENTS_AUTHORIZATION_DATA_";

    public const string GetFlatFileOffamazonpaymentsCaptureData = "_GET_FLAT_FILE_OFFAMAZONPAYMENTS_CAPTURE_DATA_";

    public const string GetFlatFileOffamazonpaymentsRefundData = "_GET_FLAT_FILE_OFFAMAZONPAYMENTS_REFUND_DATA_";
}
