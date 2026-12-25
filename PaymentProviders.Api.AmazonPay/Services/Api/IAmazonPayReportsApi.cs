using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using Refit;

namespace PaymentProviders.Api.AmazonPay.Services.Api;

internal interface IAmazonPayReportsApi
{
    [Get("/v2/reports")]
    Task<ApiResponse<GetReportsResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/reports")]
    Task<ApiResponse<CreateReportResponse>> Create([Body] CreateReportRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/reports/{reportId}")]
    Task<ApiResponse<Report>> Get(string reportId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
