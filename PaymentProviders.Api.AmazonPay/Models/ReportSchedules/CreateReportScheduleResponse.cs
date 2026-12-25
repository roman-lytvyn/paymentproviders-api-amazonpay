using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class CreateReportScheduleResponse
{
    /// <summary>Report Schedule Id Identifier.</summary>
    [JsonProperty("reportScheduleId")]
    public string? ReportScheduleId { get; set; }
}
