using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.AmazonPay.Transport;

namespace PaymentProviders.Api.AmazonPay.Models;

public class DisputeResponse
{
    /// <summary>Amazon Pay’s Dispute object identifier.</summary>
    [JsonProperty("disputeId")]
    public string? DisputeId { get; set; }

    /// <summary>Charge Identifier for which the dispute is created..</summary>
    [JsonProperty("chargeId")]
    public string? ChargeId { get; set; }

    /// <summary>The total amount that has been disputed.</summary>
    [JsonProperty("disputeAmount")]
    public Price? DisputeAmount { get; set; }

    /// <summary>Type of the dispute</summary>
    [JsonProperty("disputeType")]
    public string? DisputeType { get; set; }

    /// <summary>The reason for which the dispute has been filed.</summary>
    [JsonProperty("filingReason")]
    public string? FilingReason { get; set; }

    /// <summary>The party responsible for resolving the dispute.</summary>
    [JsonProperty("resolutionAuthority")]
    public string? ResolutionAuthority { get; set; }

    /// <summary>Time window by which merchant should respond to a dispute request, otherwise dispute will be resolved in buyer's favor.</summary>
    [JsonProperty("merchantResponseDeadline")]
    public string? MerchantResponseDeadline { get; set; }

    /// <summary>Status detail of the dispute object including latest Dispute state, resolution state and corresponding reason of the resolution.</summary>
    [JsonProperty("statusDetails")]
    public StatusDetails? StatusDetails { get; set; }

    /// <summary>Dispute details provided by the provider (PSP)</summary>
    [JsonProperty("providerMetadata")]
    public ProviderMetadata? ProviderMetadata { get; set; }

    /// <summary>The environment of the Amazon Pay API (live or sandbox).</summary>
    [JsonProperty("releaseEnvironment")]
    public string? ReleaseEnvironment { get; set; }

    /// <summary>Collection of merchants provided evidence</summary>
    [JsonProperty("merchantEvidences", ItemConverterType = typeof(FreeFormMapConverter))]
    public List<Dictionary<string, string>>? MerchantEvidences { get; set; }
}
