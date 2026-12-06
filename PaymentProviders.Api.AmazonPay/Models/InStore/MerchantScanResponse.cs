using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class MerchantScanResponse
{
    /// <summary>The Amazon Pay - generated identifier for the API request.</summary>
    [JsonProperty("chargePermissionId")]
    public string? ChargePermissionId { get; set; }
}
