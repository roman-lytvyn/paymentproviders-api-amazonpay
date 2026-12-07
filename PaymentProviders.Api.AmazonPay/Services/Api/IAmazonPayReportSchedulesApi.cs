using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using Refit;

namespace PaymentProviders.Api.AmazonPay.Services.Api;

internal interface IAmazonPayReportSchedulesApi
{
    [Get("/v2/report-schedules")]
    Task<ApiResponse<GetReportSchedulesResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/report-schedules")]
    Task<ApiResponse<CreateReportScheduleResponse>> Create([Body] CreateReportScheduleRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/report-schedules/{reportScheduleId}")]
    Task<ApiResponse<ReportSchedule>> Get(string reportScheduleId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/report-schedules/{reportScheduleId}")]
    Task<ApiResponse<Dictionary<string, dynamic>>> Cancel(string reportScheduleId, [Body] Dictionary<string, dynamic> request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
