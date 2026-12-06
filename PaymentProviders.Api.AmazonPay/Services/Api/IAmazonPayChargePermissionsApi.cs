using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using Refit;

namespace PaymentProviders.Api.AmazonPay.Services.Api;

internal interface IAmazonPayChargePermissionsApi
{
    [Get("/v2/chargePermissions/{chargePermissionId}")]
    Task<ApiResponse<ChargePermissionResponse>> Get(string chargePermissionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Patch("/v2/chargePermissions/{chargePermissionId}")]
    Task<ApiResponse<ChargePermissionResponse>> Update(string chargePermissionId, [Body] UpdateChargePermissionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/chargePermissions/{chargePermissionId}/close")]
    Task<ApiResponse<ChargePermissionResponse>> Close(string chargePermissionId, [Body] CloseChargePermissionRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
