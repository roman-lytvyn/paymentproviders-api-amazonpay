using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class PaymentPreferences
{
    /// <summary>Amazon Pay-provided description for buyer-selected payment instrument.</summary>
    [JsonProperty("paymentDescriptor")]
    public string? PaymentDescriptor { get; set; }
}
