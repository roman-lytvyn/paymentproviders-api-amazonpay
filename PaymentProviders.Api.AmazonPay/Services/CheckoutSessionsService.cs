using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using PaymentProviders.Api.AmazonPay.Transport;

namespace PaymentProviders.Api.AmazonPay.Services;

public sealed partial class CheckoutSessionsService
{
    private readonly AmazonPayTransport _transport;

    internal CheckoutSessionsService(AmazonPayTransport transport) => _transport = transport;

    /// <summary>Creates a Checkout Session.</summary>
    public Task<AmazonPayResponse<CheckoutSessionResponse>> CreateAsync(CreateCheckoutSessionRequest request, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CheckoutSessionsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Gets a Checkout Session.</summary>
    public Task<AmazonPayResponse<CheckoutSessionResponse>> GetAsync(string checkoutSessionId, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CheckoutSessionsApi.Get(checkoutSessionId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Updates a Checkout Session.</summary>
    public Task<AmazonPayResponse<CheckoutSessionResponse>> UpdateAsync(string checkoutSessionId, UpdateCheckoutSessionRequest request, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CheckoutSessionsApi.Update(checkoutSessionId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Completes a Checkout Session.</summary>
    public Task<AmazonPayResponse<CheckoutSessionResponse>> CompleteAsync(string checkoutSessionId, CompleteCheckoutSessionRequest request, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CheckoutSessionsApi.Complete(checkoutSessionId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Finalizes a Checkout Session.</summary>
    public Task<AmazonPayResponse<CheckoutSessionResponse>> FinalizeAsync(string checkoutSessionId, FinalizeCheckoutSessionRequest request, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CheckoutSessionsApi.Finalize(checkoutSessionId, request, _transport.Headers(requestOptions), cancellationToken));
}
