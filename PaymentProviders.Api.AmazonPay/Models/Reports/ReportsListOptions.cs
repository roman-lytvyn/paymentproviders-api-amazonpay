using System.Collections.Generic;
using PaymentProviders.Api.AmazonPay.Transport;

namespace PaymentProviders.Api.AmazonPay.Models;

/// <summary>Optional query parameters of <c>Reports.ListAsync</c>.</summary>
public class ReportsListOptions
{
    /// <summary>List of types of reports requested. Sent as a comma-separated list.</summary>
    /// <seealso cref="ReportTypes"/>
    public IEnumerable<string>? ReportTypes { get; set; }

    /// <summary>A list of processing statuses used to filter reports. Sent as a comma-separated list.</summary>
    /// <seealso cref="ProcessingStatus"/>
    public IEnumerable<string>? ProcessingStatuses { get; set; }

    /// <summary>The earliest report creation date and time for reports to include in the response, as yyyyMMddTHHmmssZ.</summary>
    public string? CreatedSince { get; set; }

    /// <summary>The latest report creation date and time for reports to include in the response, as yyyyMMddTHHmmssZ.</summary>
    public string? CreatedUntil { get; set; }

    /// <summary>The maximum number of reports in the response.</summary>
    public long? PageSize { get; set; }

    /// <summary>Returned when the number of results exceeds pageSize. To get the next page, send it instead of the other filters.</summary>
    public string? NextToken { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AmazonPayQuery.From(null)
            .AddJoined("reportTypes", ReportTypes)
            .AddJoined("processingStatuses", ProcessingStatuses)
            .Add("createdSince", CreatedSince)
            .Add("createdUntil", CreatedUntil)
            .Add("pageSize", PageSize)
            .Add("nextToken", NextToken)
            .Values;
}
