using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class AddressInfo
{
    /// <summary>Gets or sets address line 1.</summary>
    [JsonProperty("addressLine1")]
    public string? AddressLine1 { get; set; }

    /// <summary>Gets or sets address line 2.</summary>
    [JsonProperty("addressLine2")]
    public string? AddressLine2 { get; set; }

    /// <summary>Gets or sets the City.</summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>Gets or sets state or region.</summary>
    [JsonProperty("stateOrRegion")]
    public string? StateOrRegion { get; set; }

    /// <summary>Gets or sets postal code.</summary>
    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

    /// <summary>Gets or sets postal code.</summary>
    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }
}
