using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class UpdateChargeRequest
{
    /// <summary>charge status of any PPM transactions</summary>
    [JsonProperty("statusDetails")]
    public StatusDetailsRequest? StatusDetails { get; set; }
}
