using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using Refit;

namespace PaymentProviders.Api.AmazonPay.Services.Api;

internal interface IAmazonPayCheckoutSessionsApi
{
    [Post("/v2/checkoutSessions")]
    Task<ApiResponse<CheckoutSessionResponse>> Create([Body] CreateCheckoutSessionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/checkoutSessions/{checkoutSessionId}")]
    Task<ApiResponse<CheckoutSessionResponse>> Get(string checkoutSessionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/v2/checkoutSessions/{checkoutSessionId}")]
    Task<ApiResponse<CheckoutSessionResponse>> Update(string checkoutSessionId, [Body] UpdateCheckoutSessionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/checkoutSessions/{checkoutSessionId}/complete")]
    Task<ApiResponse<CheckoutSessionResponse>> Complete(string checkoutSessionId, [Body] CompleteCheckoutSessionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/checkoutSessions/{checkoutSessionId}/finalize")]
    Task<ApiResponse<CheckoutSessionResponse>> Finalize(string checkoutSessionId, [Body] FinalizeCheckoutSessionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
