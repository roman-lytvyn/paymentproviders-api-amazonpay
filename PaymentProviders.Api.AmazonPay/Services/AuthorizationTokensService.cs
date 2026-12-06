using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using PaymentProviders.Api.AmazonPay.Transport;

namespace PaymentProviders.Api.AmazonPay.Services;

public sealed partial class AuthorizationTokensService
{
    private readonly AmazonPayTransport _transport;

    internal AuthorizationTokensService(AmazonPayTransport transport) => _transport = transport;

    /// <summary>Exchanges an MWS authorization token for an authorization token.</summary>
    public Task<AmazonPayResponse<AuthorizationTokenResponse>> GetAsync(string mwsAuthToken, AuthorizationTokensGetOptions? options = null, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.AuthorizationTokensApi.Get(mwsAuthToken, AmazonPayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
