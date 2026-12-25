using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using PaymentProviders.Api.AmazonPay.Transport;

namespace PaymentProviders.Api.AmazonPay.Services;

public sealed partial class ReportDocumentsService
{
    private readonly AmazonPayTransport _transport;

    internal ReportDocumentsService(AmazonPayTransport transport) => _transport = transport;

    /// <summary>Gets the document of a report.</summary>
    public Task<AmazonPayResponse<GetReportDocumentResponse>> GetAsync(string reportDocumentId, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportDocumentsApi.Get(reportDocumentId, _transport.Headers(requestOptions), cancellationToken));
}
