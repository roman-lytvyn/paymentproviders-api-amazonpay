using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class Reason
{
    /// <summary>Reason code for current state.</summary>
    [JsonProperty("reasonCode")]
    public string? ReasonCode { get; set; }

    /// <summary>An optional description of the Checkout Session state.</summary>
    [JsonProperty("reasonDescription")]
    public string? ReasonDescription { get; set; }
}
