using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class CreateReportRequest
{
    /// <summary>Type of report to be created.</summary>
    /// <seealso cref="ReportTypes"/>
    [JsonProperty("reportType")]
    public string? ReportType { get; set; }

    /// <summary>Time from which the transactions are included in the report.</summary>
    [JsonProperty("startTime")]
    public string? StartTime { get; set; }

    /// <summary>Time until which the transactions are included in the report.</summary>
    [JsonProperty("endTime")]
    public string? EndTime { get; set; }
}
