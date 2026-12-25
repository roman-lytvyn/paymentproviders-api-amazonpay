using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using PaymentProviders.Api.AmazonPay.Transport;

namespace PaymentProviders.Api.AmazonPay.Services;

public sealed partial class ReportsService
{
    private readonly AmazonPayTransport _transport;

    internal ReportsService(AmazonPayTransport transport) => _transport = transport;

    /// <summary>Gets the reports that match the filters.</summary>
    public Task<AmazonPayResponse<GetReportsResponse>> ListAsync(ReportsListOptions? options = null, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportsApi.List(AmazonPayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Requests the creation of a report.</summary>
    public Task<AmazonPayResponse<CreateReportResponse>> CreateAsync(CreateReportRequest request, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Gets a report.</summary>
    public Task<AmazonPayResponse<Report>> GetAsync(string reportId, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportsApi.Get(reportId, _transport.Headers(requestOptions), cancellationToken));
}
