using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class StoreLocation
{
    /// <summary>Address name.</summary>
    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }
}
