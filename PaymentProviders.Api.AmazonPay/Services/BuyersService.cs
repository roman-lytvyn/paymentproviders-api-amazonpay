using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using PaymentProviders.Api.AmazonPay.Transport;

namespace PaymentProviders.Api.AmazonPay.Services;

public sealed partial class BuyersService
{
    private readonly AmazonPayTransport _transport;

    internal BuyersService(AmazonPayTransport transport) => _transport = transport;

    /// <summary>Gets the details of a buyer.</summary>
    public Task<AmazonPayResponse<BuyerResponse>> GetAsync(string buyerToken, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.BuyersApi.Get(buyerToken, _transport.Headers(requestOptions), cancellationToken));
}
