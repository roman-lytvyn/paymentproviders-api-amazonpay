using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using PaymentProviders.Api.AmazonPay.Transport;

namespace PaymentProviders.Api.AmazonPay.Services;

public sealed partial class MerchantAccountsService
{
    private readonly AmazonPayTransport _transport;

    internal MerchantAccountsService(AmazonPayTransport transport) => _transport = transport;

    /// <summary>Creates an Amazon Pay account for a merchant partner.</summary>
    public Task<AmazonPayResponse<RegisterAmazonPayAccountResponse>> RegisterAsync(RegisterAmazonPayAccountRequest request, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantAccountsApi.Register(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Updates a merchant account.</summary>
    public Task<AmazonPayResponse<Dictionary<string, dynamic>>> UpdateAsync(string merchantAccountId, UpdateAmazonPayAccountRequest request, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantAccountsApi.Update(merchantAccountId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Closes a merchant account.</summary>
    public Task<AmazonPayResponse<Dictionary<string, dynamic>>> DeleteAsync(string merchantAccountId, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.MerchantAccountsApi.Delete(merchantAccountId, _transport.Headers(requestOptions), cancellationToken));
}
