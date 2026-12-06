using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using PaymentProviders.Api.AmazonPay.Transport;

namespace PaymentProviders.Api.AmazonPay.Services;

public sealed partial class DeliveryTrackersService
{
    private readonly AmazonPayTransport _transport;

    internal DeliveryTrackersService(AmazonPayTransport transport) => _transport = transport;

    /// <summary>Sends the delivery details of a shipment.</summary>
    public Task<AmazonPayResponse<DeliveryTrackerResponse>> CreateAsync(DeliveryTrackerRequest request, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DeliveryTrackersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));
}
