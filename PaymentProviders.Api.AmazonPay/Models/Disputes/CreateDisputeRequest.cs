using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class CreateDisputeRequest
{
    /// <summary>Charge identifier.</summary>
    [JsonProperty("chargeId")]
    public string? ChargeId { get; set; }

    /// <summary>Dispute amount and currency code</summary>
    [JsonProperty("disputeAmount")]
    public Price? DisputeAmount { get; set; }

    /// <summary>Reason for which the dispute has been filed</summary>
    [JsonProperty("filingReason")]
    public string? FilingReason { get; set; }

    /// <summary>Time the dispute was filed</summary>
    [JsonProperty("filingTimestamp")]
    public string? FilingTimestamp { get; set; }

    /// <summary>Status detail of the dispute object including latest Dispute state and corresponding reason.</summary>
    [JsonProperty("statusDetails")]
    public StatusDetailsRequest? StatusDetails { get; set; }

    /// <summary>Time window by which merchant should respond to a dispute request, otherwise dispute will be resolved in buyer's favour.</summary>
    [JsonProperty("merchantResponseDeadline")]
    public string? MerchantResponseDeadline { get; set; }

    /// <summary>Partners details containing attributes like partner Dispute identifier</summary>
    [JsonProperty("providerMetadata")]
    public ProviderMetadata? ProviderMetadata { get; set; }
}
