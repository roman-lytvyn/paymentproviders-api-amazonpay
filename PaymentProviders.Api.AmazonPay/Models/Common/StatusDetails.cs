using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class StatusDetails
{
    /// <summary>Current object state.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Reason code for current state.</summary>
    [JsonProperty("reasonCode")]
    public string? ReasonCode { get; set; }

    /// <summary>An optional description of the Checkout Session state.</summary>
    [JsonProperty("reasonDescription")]
    public string? ReasonDescription { get; set; }

    /// <summary>This property is only present for Dispute API resposne and if Dispute state is Resolved or Closed</summary>
    [JsonProperty("resolution")]
    public string? Resolution { get; set; }

    /// <summary>UTC date and time when the state was last updated in ISO 8601 format.</summary>
    [JsonProperty("lastUpdatedTimestamp")]
    public string? LastUpdatedTimestamp { get; set; }
}
