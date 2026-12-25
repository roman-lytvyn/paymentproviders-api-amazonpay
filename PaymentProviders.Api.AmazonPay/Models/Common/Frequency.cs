using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

/// <summary>Frequency at which the buyer will be charged using a recurring Charge Permission.</summary>
public class Frequency
{
    /// <summary>Frequency unit for each billing cycle. Supported values: 'Year', 'Month', 'Week', 'Day'.</summary>
    /// <seealso cref="FrequencyUnit"/>
    [JsonProperty("unit")]
    public string? Unit { get; set; }

    /// <summary>Number of frequency units per billing cycle. For example, to specify a weekly cycle set unit to Week and value to 1.</summary>
    [JsonProperty("value")]
    public long? Value { get; set; }
}
