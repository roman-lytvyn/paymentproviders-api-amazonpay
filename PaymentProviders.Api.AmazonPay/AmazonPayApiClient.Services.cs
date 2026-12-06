using PaymentProviders.Api.AmazonPay.Services;
using PaymentProviders.Api.AmazonPay.Transport;

namespace PaymentProviders.Api.AmazonPay;

public sealed partial class AmazonPayApiClient
{
    public CheckoutSessionsService CheckoutSessions { get; private set; } = null!;

    public ChargePermissionsService ChargePermissions { get; private set; } = null!;

    public ChargesService Charges { get; private set; } = null!;

    public RefundsService Refunds { get; private set; } = null!;

    public BuyersService Buyers { get; private set; } = null!;

    public ReportsService Reports { get; private set; } = null!;

    public ReportDocumentsService ReportDocuments { get; private set; } = null!;

    public ReportSchedulesService ReportSchedules { get; private set; } = null!;

    public DisputesService Disputes { get; private set; } = null!;

    public FilesService Files { get; private set; } = null!;

    public MerchantAccountsService MerchantAccounts { get; private set; } = null!;

    public DeliveryTrackersService DeliveryTrackers { get; private set; } = null!;

    public AuthorizationTokensService AuthorizationTokens { get; private set; } = null!;

    public InStoreService InStore { get; private set; } = null!;

    private void CreateServices(AmazonPayTransport transport)
    {
        CheckoutSessions = new CheckoutSessionsService(transport);
        ChargePermissions = new ChargePermissionsService(transport);
        Charges = new ChargesService(transport);
        Refunds = new RefundsService(transport);
        Buyers = new BuyersService(transport);
        Reports = new ReportsService(transport);
        ReportDocuments = new ReportDocumentsService(transport);
        ReportSchedules = new ReportSchedulesService(transport);
        Disputes = new DisputesService(transport);
        Files = new FilesService(transport);
        MerchantAccounts = new MerchantAccountsService(transport);
        DeliveryTrackers = new DeliveryTrackersService(transport);
        AuthorizationTokens = new AuthorizationTokensService(transport);
        InStore = new InStoreService(transport);
    }
}
