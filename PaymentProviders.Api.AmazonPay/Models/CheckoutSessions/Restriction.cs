using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class Restriction
{
    /// <summary>List of country-specific states that should or should not be restricted based on addressRestrictions.type parameter.</summary>
    [JsonProperty("statesOrRegions")]
    public List<string>? StatesOrRegions { get; set; }

    /// <summary>List of country-specific zip codes that should or should not be restricted based on addressRestrictions.type parameter</summary>
    [JsonProperty("zipCodes")]
    public List<string>? ZipCodes { get; set; }
}
