using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class ReportSchedule
{
    /// <summary>The report schedule identifier.</summary>
    [JsonProperty("reportScheduleId")]
    public string? ReportScheduleId { get; set; }

    /// <summary>The type of the scheduled report.</summary>
    /// <seealso cref="ReportTypes"/>
    [JsonProperty("reportType")]
    public string? ReportType { get; set; }

    /// <summary>Frequency defining the interval between report creations.</summary>
    /// <seealso cref="ScheduleFrequency"/>
    [JsonProperty("scheduleFrequency")]
    public string? ScheduleFrequency { get; set; }

    /// <summary>Time when the next report will be created.</summary>
    [JsonProperty("nextReportCreationTime")]
    public string? NextReportCreationTime { get; set; }
}
