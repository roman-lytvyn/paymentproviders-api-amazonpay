using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class AddressWithId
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

    /// <summary>Address name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The third line of the address.</summary>
    [JsonProperty("addressLine3")]
    public string? AddressLine3 { get; set; }

    /// <summary>Phone number.</summary>
    [JsonProperty("phoneNumber")]
    public string? PhoneNumber { get; set; }

    /// <summary>County of the address.</summary>
    [JsonProperty("county")]
    public string? County { get; set; }

    /// <summary>District of the address.</summary>
    [JsonProperty("district")]
    public string? District { get; set; }

    /// <summary>Amazon Address ID from shippingAddressList in PayAndShipMultiAddress productType.</summary>
    [JsonProperty("addressId")]
    public string? AddressId { get; set; }
}
