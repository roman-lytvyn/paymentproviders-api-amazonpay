using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using Refit;

namespace PaymentProviders.Api.AmazonPay.Services.Api;

internal interface IAmazonPayRefundsApi
{
    [Post("/v2/refunds")]
    Task<ApiResponse<RefundResponse>> Create([Body] CreateRefundRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/refunds/{refundId}")]
    Task<ApiResponse<RefundResponse>> Get(string refundId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
