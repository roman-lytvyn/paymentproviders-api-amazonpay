using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class Metadata
{
    /// <summary>Any custom note that the merchant wants to add for the purchase.</summary>
    [JsonProperty("merchantNote")]
    public string? MerchantNote { get; set; }

    /// <summary>Any additional information that you want to include with this order reference.</summary>
    [JsonProperty("customInformation")]
    public string? CustomInformation { get; set; }

    /// <summary>Includes merchant store name and order Id.</summary>
    [JsonProperty("communicationContext")]
    public CommunicationContext? CommunicationContext { get; set; }
}
