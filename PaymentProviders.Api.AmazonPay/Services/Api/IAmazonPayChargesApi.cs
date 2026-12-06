using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using Refit;

namespace PaymentProviders.Api.AmazonPay.Services.Api;

internal interface IAmazonPayChargesApi
{
    [Post("/v2/charges")]
    Task<ApiResponse<ChargeResponse>> Create([Body] CreateChargeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/charges/{chargeId}")]
    Task<ApiResponse<ChargeResponse>> Get(string chargeId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/v2/charges/{chargeId}")]
    Task<ApiResponse<ChargeResponse>> Update(string chargeId, [Body] UpdateChargeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/charges/{chargeId}/capture")]
    Task<ApiResponse<ChargeResponse>> Capture(string chargeId, [Body] CaptureChargeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/charges/{chargeId}/cancel")]
    Task<ApiResponse<ChargeResponse>> Cancel(string chargeId, [Body] CancelChargeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
