using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class ProviderMetadata
{
    /// <summary>Payment service provider (PSP)-provided order identifier.</summary>
    [JsonProperty("providerReferenceId")]
    public string? ProviderReferenceId { get; set; }

    /// <summary>Payment service provider (PSP)-provided dispute identifier.</summary>
    [JsonProperty("providerDisputeId")]
    public string? ProviderDisputeId { get; set; }
}
