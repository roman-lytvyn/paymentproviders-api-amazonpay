using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using Refit;

namespace PaymentProviders.Api.AmazonPay.Services.Api;

internal interface IAmazonPayReportDocumentsApi
{
    [Get("/v2/report-documents/{reportDocumentId}")]
    Task<ApiResponse<GetReportDocumentResponse>> Get(string reportDocumentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
