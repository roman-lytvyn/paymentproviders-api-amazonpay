using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using PaymentProviders.Api.AmazonPay.Transport;

namespace PaymentProviders.Api.AmazonPay.Services;

public sealed partial class FilesService
{
    private readonly AmazonPayTransport _transport;

    internal FilesService(AmazonPayTransport transport) => _transport = transport;

    /// <summary>Creates a file and returns the address to upload it to.</summary>
    public Task<AmazonPayResponse<FileResponse>> UploadAsync(UploadFileRequest request, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.FilesApi.Upload(request, _transport.Headers(requestOptions), cancellationToken));
}
