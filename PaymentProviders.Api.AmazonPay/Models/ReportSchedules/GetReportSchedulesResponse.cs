using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class GetReportSchedulesResponse
{
    /// <summary>A list of report schedule objects matching the search criteria.</summary>
    [JsonProperty("reportSchedules")]
    public List<ReportSchedule>? ReportSchedules { get; set; }
}
