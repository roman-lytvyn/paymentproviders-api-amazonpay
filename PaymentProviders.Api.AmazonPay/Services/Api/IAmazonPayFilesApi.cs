using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using Refit;

namespace PaymentProviders.Api.AmazonPay.Services.Api;

internal interface IAmazonPayFilesApi
{
    [Post("/v2/files")]
    Task<ApiResponse<FileResponse>> Upload([Body] UploadFileRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
