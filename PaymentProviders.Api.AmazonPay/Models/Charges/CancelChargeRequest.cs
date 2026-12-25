using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class CancelChargeRequest
{
    /// <summary>Merchant-provided reason for canceling Charge.</summary>
    [JsonProperty("cancellationReason")]
    public string? CancellationReason { get; set; }
}
