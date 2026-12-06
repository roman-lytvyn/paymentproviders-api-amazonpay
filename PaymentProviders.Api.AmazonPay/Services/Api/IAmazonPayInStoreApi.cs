using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using Refit;

namespace PaymentProviders.Api.AmazonPay.Services.Api;

internal interface IAmazonPayInStoreApi
{
    [Post("/v2/in-store/merchantScan")]
    Task<ApiResponse<MerchantScanResponse>> MerchantScan([Body] MerchantScanRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/in-store/charge")]
    Task<ApiResponse<ChargeResponse>> Charge([Body] CreateChargeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/in-store/refund")]
    Task<ApiResponse<RefundResponse>> Refund([Body] CreateRefundRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
