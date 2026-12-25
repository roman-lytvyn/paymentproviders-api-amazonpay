using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class FileResponse
{
    /// <summary>Amazon Pay File ID generated from request.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>File type (e.g., "jpg").</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Purpose of the file (e.g., "disputeEvidence").</summary>
    [JsonProperty("purpose")]
    public string? Purpose { get; set; }

    /// <summary>Timestamp when the file was uploaded (ISO 8601 format).</summary>
    [JsonProperty("uploadTimestamp")]
    public string? UploadTimestamp { get; set; }

    /// <summary>URL to access the uploaded file.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }

    /// <summary>Expiration timestamp of the URL (ISO 8601 format).</summary>
    [JsonProperty("urlExpirationTimeStamp")]
    public string? UrlExpirationTimeStamp { get; set; }
}
