using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class CommunicationContext
{
    /// <summary>The identifier of the store from which the purchase is initiated.</summary>
    [JsonProperty("merchantStoreName")]
    public string? MerchantStoreName { get; set; }

    /// <summary>The merchant-specified identifier of this order.</summary>
    [JsonProperty("merchantOrderId")]
    public string? MerchantOrderId { get; set; }
}
