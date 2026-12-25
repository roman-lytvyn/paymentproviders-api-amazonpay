using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class StatusDetailsRequest
{
    /// <summary>Current object state.</summary>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>Reason code for current state.</summary>
    [JsonProperty("reasonCode")]
    public string? ReasonCode { get; set; }

    /// <summary>An optional description of the state.</summary>
    [JsonProperty("reasonDescription")]
    public string? ReasonDescription { get; set; }

    /// <summary>State describing the outcome resolution of the dispute</summary>
    [JsonProperty("resolution")]
    public string? Resolution { get; set; }

    /// <summary>UTC date and time when the state was last updated in ISO 8601 format.</summary>
    [JsonProperty("lastUpdatedTimestamp")]
    public string? LastUpdatedTimestamp { get; set; }
}
