using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using PaymentProviders.Api.AmazonPay.Transport;

namespace PaymentProviders.Api.AmazonPay.Services;

public sealed partial class ChargePermissionsService
{
    private readonly AmazonPayTransport _transport;

    internal ChargePermissionsService(AmazonPayTransport transport) => _transport = transport;

    /// <summary>Gets a Charge Permission.</summary>
    public Task<AmazonPayResponse<ChargePermissionResponse>> GetAsync(string chargePermissionId, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChargePermissionsApi.Get(chargePermissionId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Updates a Charge Permission.</summary>
    public Task<AmazonPayResponse<ChargePermissionResponse>> UpdateAsync(string chargePermissionId, UpdateChargePermissionRequest request, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChargePermissionsApi.Update(chargePermissionId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Closes a Charge Permission.</summary>
    public Task<AmazonPayResponse<ChargePermissionResponse>> CloseAsync(string chargePermissionId, CloseChargePermissionRequest request, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ChargePermissionsApi.Close(chargePermissionId, request, _transport.Headers(requestOptions), cancellationToken));
}
