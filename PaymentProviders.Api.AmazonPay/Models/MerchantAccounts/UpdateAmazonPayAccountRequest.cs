using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class UpdateAmazonPayAccountRequest
{
    /// <summary>Gets or sets the business details.</summary>
    [JsonProperty("businessInfo")]
    public BusinessInfo? BusinessInfo { get; set; }

    /// <summary>Gets or sets the primary contact person.</summary>
    [JsonProperty("primaryContactPerson")]
    public Person? PrimaryContactPerson { get; set; }
}
