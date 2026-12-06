using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class BusinessInfo
{
    /// <summary>Gets or sets the business type.</summary>
    /// <seealso cref="BusinessType"/>
    [JsonProperty("businessType")]
    public string? BusinessType { get; set; }

    /// <summary>Gets or sets the country of establishment.</summary>
    [JsonProperty("countryOfEstablishment")]
    public string? CountryOfEstablishment { get; set; }

    /// <summary>Gets or sets the business legal name.</summary>
    [JsonProperty("businessLegalName")]
    public string? BusinessLegalName { get; set; }

    /// <summary>Gets or sets the business address.</summary>
    [JsonProperty("businessAddress")]
    public AddressInfo? BusinessAddress { get; set; }
}
