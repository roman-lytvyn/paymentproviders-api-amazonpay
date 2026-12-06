using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class UpdateDisputeRequest
{
    /// <summary>Status detail of the dispute object including latest Dispute state and corresponding reason</summary>
    [JsonProperty("statusDetails")]
    public StatusDetailsRequest? StatusDetails { get; set; }

    /// <summary>This field is required when calling Update API for update reason – Close. This represents timestamp when the dispute was closed.</summary>
    [JsonProperty("closureTimestamp")]
    public string? ClosureTimestamp { get; set; }
}
