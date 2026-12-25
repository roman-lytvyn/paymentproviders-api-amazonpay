using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class CreateReportScheduleRequest
{
    /// <summary>Type of the report for the schedule</summary>
    /// <seealso cref="ReportTypes"/>
    [JsonProperty("reportType")]
    public string? ReportType { get; set; }

    /// <summary>Frequency in which the report shall be created.</summary>
    /// <seealso cref="ScheduleFrequency"/>
    [JsonProperty("scheduleFrequency")]
    public string? ScheduleFrequency { get; set; }

    /// <summary>ISO 8601 time defining the next report creation time.</summary>
    [JsonProperty("nextReportCreationTime")]
    public string? NextReportCreationTime { get; set; }

    /// <summary>If true deletes an existing report schedule for the given report type. The API returns an array, if a schedule for the given report type already exists and set to false.</summary>
    [JsonProperty("deleteExistingSchedule")]
    public bool? DeleteExistingSchedule { get; set; }
}
