using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using PaymentProviders.Api.AmazonPay.Transport;

namespace PaymentProviders.Api.AmazonPay.Services;

public sealed partial class DisputesService
{
    private readonly AmazonPayTransport _transport;

    internal DisputesService(AmazonPayTransport transport) => _transport = transport;

    /// <summary>Creates a dispute.</summary>
    public Task<AmazonPayResponse<DisputeResponse>> CreateAsync(CreateDisputeRequest request, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Gets a dispute.</summary>
    public Task<AmazonPayResponse<DisputeResponse>> GetAsync(string disputeId, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Get(disputeId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Updates a dispute.</summary>
    public Task<AmazonPayResponse<DisputeResponse>> UpdateAsync(string disputeId, UpdateDisputeRequest request, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Update(disputeId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Contests a dispute.</summary>
    public Task<AmazonPayResponse<DisputeResponse>> ContestAsync(string disputeId, ContestDisputeRequest request, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Contest(disputeId, request, _transport.Headers(requestOptions), cancellationToken));
}
