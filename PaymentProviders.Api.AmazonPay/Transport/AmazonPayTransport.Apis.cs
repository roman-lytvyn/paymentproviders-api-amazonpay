using System;
using System.Net.Http;
using PaymentProviders.Api.AmazonPay.Services.Api;
using Refit;

namespace PaymentProviders.Api.AmazonPay.Transport;

internal sealed partial class AmazonPayTransport
{
    internal IAmazonPayCheckoutSessionsApi CheckoutSessionsApi { get; private set; } = null!;
    internal IAmazonPayChargePermissionsApi ChargePermissionsApi { get; private set; } = null!;
    internal IAmazonPayChargesApi ChargesApi { get; private set; } = null!;
    internal IAmazonPayRefundsApi RefundsApi { get; private set; } = null!;
    internal IAmazonPayBuyersApi BuyersApi { get; private set; } = null!;
    internal IAmazonPayReportsApi ReportsApi { get; private set; } = null!;
    internal IAmazonPayReportDocumentsApi ReportDocumentsApi { get; private set; } = null!;
    internal IAmazonPayReportSchedulesApi ReportSchedulesApi { get; private set; } = null!;
    internal IAmazonPayDisputesApi DisputesApi { get; private set; } = null!;
    internal IAmazonPayFilesApi FilesApi { get; private set; } = null!;
    internal IAmazonPayMerchantAccountsApi MerchantAccountsApi { get; private set; } = null!;
    internal IAmazonPayDeliveryTrackersApi DeliveryTrackersApi { get; private set; } = null!;
    internal IAmazonPayAuthorizationTokensApi AuthorizationTokensApi { get; private set; } = null!;
    internal IAmazonPayInStoreApi InStoreApi { get; private set; } = null!;

    private void CreateApis(Func<string, HttpClient> client, RefitSettings refitSettings)
    {
        CheckoutSessionsApi = RestService.For<IAmazonPayCheckoutSessionsApi>(client("default"), refitSettings);
        ChargePermissionsApi = RestService.For<IAmazonPayChargePermissionsApi>(client("default"), refitSettings);
        ChargesApi = RestService.For<IAmazonPayChargesApi>(client("default"), refitSettings);
        RefundsApi = RestService.For<IAmazonPayRefundsApi>(client("default"), refitSettings);
        BuyersApi = RestService.For<IAmazonPayBuyersApi>(client("default"), refitSettings);
        ReportsApi = RestService.For<IAmazonPayReportsApi>(client("default"), refitSettings);
        ReportDocumentsApi = RestService.For<IAmazonPayReportDocumentsApi>(client("default"), refitSettings);
        ReportSchedulesApi = RestService.For<IAmazonPayReportSchedulesApi>(client("default"), refitSettings);
        DisputesApi = RestService.For<IAmazonPayDisputesApi>(client("default"), refitSettings);
        FilesApi = RestService.For<IAmazonPayFilesApi>(client("default"), refitSettings);
        MerchantAccountsApi = RestService.For<IAmazonPayMerchantAccountsApi>(client("default"), refitSettings);
        DeliveryTrackersApi = RestService.For<IAmazonPayDeliveryTrackersApi>(client("default"), refitSettings);
        AuthorizationTokensApi = RestService.For<IAmazonPayAuthorizationTokensApi>(client("default"), refitSettings);
        InStoreApi = RestService.For<IAmazonPayInStoreApi>(client("default"), refitSettings);
    }
}
