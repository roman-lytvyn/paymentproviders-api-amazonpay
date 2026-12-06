using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using PaymentProviders.Api.AmazonPay.Transport;

namespace PaymentProviders.Api.AmazonPay.Services;

public sealed partial class InStoreService
{
    private readonly AmazonPayTransport _transport;

    internal InStoreService(AmazonPayTransport transport) => _transport = transport;

    /// <summary>Scans the code a buyer shows in a store.</summary>
    public Task<AmazonPayResponse<MerchantScanResponse>> MerchantScanAsync(MerchantScanRequest request, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InStoreApi.MerchantScan(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Creates a Charge for an in-store purchase.</summary>
    public Task<AmazonPayResponse<ChargeResponse>> ChargeAsync(CreateChargeRequest request, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InStoreApi.Charge(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Creates a Refund for an in-store purchase.</summary>
    public Task<AmazonPayResponse<RefundResponse>> RefundAsync(CreateRefundRequest request, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InStoreApi.Refund(request, _transport.Headers(requestOptions), cancellationToken));
}
