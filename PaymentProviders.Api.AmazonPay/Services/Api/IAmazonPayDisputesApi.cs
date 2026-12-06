using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using Refit;

namespace PaymentProviders.Api.AmazonPay.Services.Api;

internal interface IAmazonPayDisputesApi
{
    [Post("/v2/disputes")]
    Task<ApiResponse<DisputeResponse>> Create([Body] CreateDisputeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/disputes/{disputeId}")]
    Task<ApiResponse<DisputeResponse>> Get(string disputeId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/v2/disputes/{disputeId}")]
    Task<ApiResponse<DisputeResponse>> Update(string disputeId, [Body] UpdateDisputeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/disputes/{disputeId}/contest")]
    Task<ApiResponse<DisputeResponse>> Contest(string disputeId, [Body] ContestDisputeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
