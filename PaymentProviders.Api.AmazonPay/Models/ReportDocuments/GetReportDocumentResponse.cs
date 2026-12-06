using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class GetReportDocumentResponse
{
    /// <summary>Report Document Id Identifier.</summary>
    [JsonProperty("reportDocumentId")]
    public string? ReportDocumentId { get; set; }

    /// <summary>URL Identifier.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }

    /// <summary>Compression Algorithm Identifier.</summary>
    [JsonProperty("compressionAlgorithm")]
    public string? CompressionAlgorithm { get; set; }
}
