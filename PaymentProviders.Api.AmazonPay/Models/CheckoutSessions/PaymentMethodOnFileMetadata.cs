using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class PaymentMethodOnFileMetadata
{
    /// <summary>Whether or not to trigger only setup flow to setup payment method on file.</summary>
    [JsonProperty("setupOnly")]
    public bool? SetupOnly { get; set; }
}
