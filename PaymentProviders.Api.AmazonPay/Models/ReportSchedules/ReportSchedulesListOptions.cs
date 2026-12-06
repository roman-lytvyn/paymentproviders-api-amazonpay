using System.Collections.Generic;
using PaymentProviders.Api.AmazonPay.Transport;

namespace PaymentProviders.Api.AmazonPay.Models;

/// <summary>Optional query parameters of <c>ReportSchedules.ListAsync</c>.</summary>
public class ReportSchedulesListOptions
{
    /// <summary>List of report types. Sent as a comma-separated list.</summary>
    /// <seealso cref="ReportTypes"/>
    public IEnumerable<string>? ReportTypes { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AmazonPayQuery.From(null)
            .AddJoined("reportTypes", ReportTypes)
            .Values;
}
