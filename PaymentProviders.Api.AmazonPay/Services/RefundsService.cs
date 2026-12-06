using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using PaymentProviders.Api.AmazonPay.Transport;

namespace PaymentProviders.Api.AmazonPay.Services;

public sealed partial class RefundsService
{
    private readonly AmazonPayTransport _transport;

    internal RefundsService(AmazonPayTransport transport) => _transport = transport;

    /// <summary>Creates a Refund.</summary>
    public Task<AmazonPayResponse<RefundResponse>> CreateAsync(CreateRefundRequest request, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Gets a Refund.</summary>
    public Task<AmazonPayResponse<RefundResponse>> GetAsync(string refundId, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.Get(refundId, _transport.Headers(requestOptions), cancellationToken));
}
