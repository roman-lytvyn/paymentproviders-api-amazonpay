using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class UpdateChargePermissionRequest
{
    /// <summary>Merchant-provided order info.</summary>
    [JsonProperty("merchantMetadata")]
    public MerchantMetadata? MerchantMetadata { get; set; }

    /// <summary>Metadata about how the recurring Charge Permission will be used.</summary>
    [JsonProperty("recurringMetadata")]
    public RecurringMetadata? RecurringMetadata { get; set; }
}
