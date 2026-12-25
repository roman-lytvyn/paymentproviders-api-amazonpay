using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class CreateReportResponse
{
    /// <summary>Report Id Identifier.</summary>
    [JsonProperty("reportId")]
    public string? ReportId { get; set; }
}
