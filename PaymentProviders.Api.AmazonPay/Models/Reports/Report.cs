using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class Report
{
    /// <summary>The report identifier.</summary>
    [JsonProperty("reportId")]
    public string? ReportId { get; set; }

    /// <summary>The type of the report.</summary>
    /// <seealso cref="ReportTypes"/>
    [JsonProperty("reportType")]
    public string? ReportType { get; set; }

    /// <summary>Time from which the transactions are included in the report.</summary>
    [JsonProperty("startTime")]
    public string? StartTime { get; set; }

    /// <summary>Time to which the transactions are included in the report.</summary>
    [JsonProperty("endTime")]
    public string? EndTime { get; set; }

    /// <summary>Time at which the request to create the report was received.</summary>
    [JsonProperty("createdTime")]
    public string? CreatedTime { get; set; }

    /// <summary>The processing status of the report.</summary>
    /// <seealso cref="ProcessingStatus"/>
    [JsonProperty("processingStatus")]
    public string? ProcessingStatus { get; set; }

    /// <summary>Time at which the request to create report was processed (started processing).</summary>
    [JsonProperty("processingStartTime")]
    public string? ProcessingStartTime { get; set; }

    /// <summary>Time at which the report request was completed and the report was generated.</summary>
    [JsonProperty("processingEndTime")]
    public string? ProcessingEndTime { get; set; }

    /// <summary>The report document identifier.</summary>
    [JsonProperty("reportDocumentId")]
    public string? ReportDocumentId { get; set; }
}
