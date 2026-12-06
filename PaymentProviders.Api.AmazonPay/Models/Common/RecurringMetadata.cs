using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class RecurringMetadata
{
    /// <summary>Recurring metadata charge frequency</summary>
    [JsonProperty("frequency")]
    public Frequency? Frequency { get; set; }

    /// <summary>Optional metadata transaction amount</summary>
    [JsonProperty("amount")]
    public Price? Amount { get; set; }
}
