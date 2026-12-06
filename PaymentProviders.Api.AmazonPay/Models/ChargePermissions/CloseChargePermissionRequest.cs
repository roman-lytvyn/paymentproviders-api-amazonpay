using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class CloseChargePermissionRequest
{
    /// <summary>Merchant-provided reason for closing Charge Permission.</summary>
    [JsonProperty("closureReason")]
    public string? ClosureReason { get; set; }

    /// <summary>Cancels pending charges. Default: false.</summary>
    [JsonProperty("cancelPendingCharges")]
    public bool? CancelPendingCharges { get; set; }
}
