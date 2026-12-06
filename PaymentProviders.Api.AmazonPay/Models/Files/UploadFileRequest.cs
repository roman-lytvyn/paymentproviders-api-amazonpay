using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class UploadFileRequest
{
    /// <summary>Type of the file format. File type can be of format png, jpg, pdf, etc</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Intent of the file being uploaded. File purpose possible values are disputeEvidence</summary>
    [JsonProperty("purpose")]
    public string? Purpose { get; set; }
}
