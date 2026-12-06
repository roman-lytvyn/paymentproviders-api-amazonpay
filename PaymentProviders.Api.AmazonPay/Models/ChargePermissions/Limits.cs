using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class Limits
{
    [JsonProperty("amountLimit")]
    public Price? AmountLimit { get; set; }

    [JsonProperty("amountBalance")]
    public Price? AmountBalance { get; set; }
}
