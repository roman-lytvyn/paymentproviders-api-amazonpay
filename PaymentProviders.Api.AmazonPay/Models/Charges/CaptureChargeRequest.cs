using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class CaptureChargeRequest
{
    /// <summary>Amount to capture.</summary>
    [JsonProperty("captureAmount")]
    public Price? CaptureAmount { get; set; }

    /// <summary>Description shown on the buyer's payment instrument statement..</summary>
    [JsonProperty("softDescriptor")]
    public string? SoftDescriptor { get; set; }
}
