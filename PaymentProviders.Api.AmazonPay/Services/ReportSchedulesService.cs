using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using PaymentProviders.Api.AmazonPay.Transport;

namespace PaymentProviders.Api.AmazonPay.Services;

public sealed partial class ReportSchedulesService
{
    private readonly AmazonPayTransport _transport;

    internal ReportSchedulesService(AmazonPayTransport transport) => _transport = transport;

    /// <summary>Gets the report schedules.</summary>
    public Task<AmazonPayResponse<GetReportSchedulesResponse>> ListAsync(ReportSchedulesListOptions? options = null, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportSchedulesApi.List(AmazonPayQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Creates a report schedule.</summary>
    public Task<AmazonPayResponse<CreateReportScheduleResponse>> CreateAsync(CreateReportScheduleRequest request, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportSchedulesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Gets a report schedule.</summary>
    public Task<AmazonPayResponse<ReportSchedule>> GetAsync(string reportScheduleId, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportSchedulesApi.Get(reportScheduleId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>Cancels a report schedule.</summary>
    public Task<AmazonPayResponse<Dictionary<string, dynamic>>> CancelAsync(string reportScheduleId, Dictionary<string, dynamic> request, AmazonPayRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.ReportSchedulesApi.Cancel(reportScheduleId, request, _transport.Headers(requestOptions), cancellationToken));
}
