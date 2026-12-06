using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using PaymentProviders.Api.AmazonPay.Transport;

namespace PaymentProviders.Api.AmazonPay.Services;

public sealed partial class ChargesService
{
    private readonly AmazonPayTransport _transport;

    internal ChargesService(AmazonPayTransport transport) => _transport = transport;

    /// <summary>Creates a Charge.</summary>
    public Task<AmazonPayResponse<ChargeResponse>> CreateAsync(CreateChargeRequest request, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChargesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Gets a Charge.</summary>
    public Task<AmazonPayResponse<ChargeResponse>> GetAsync(string chargeId, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChargesApi.Get(chargeId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Updates a Charge.</summary>
    public Task<AmazonPayResponse<ChargeResponse>> UpdateAsync(string chargeId, UpdateChargeRequest request, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChargesApi.Update(chargeId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Captures a Charge.</summary>
    public Task<AmazonPayResponse<ChargeResponse>> CaptureAsync(string chargeId, CaptureChargeRequest request, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChargesApi.Capture(chargeId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Cancels a Charge.</summary>
    public Task<AmazonPayResponse<ChargeResponse>> CancelAsync(string chargeId, CancelChargeRequest request, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChargesApi.Cancel(chargeId, request, _transport.Headers(requestOptions), cancellationToken));
}
