using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

/// <summary>Country-based address restrictions.</summary>
public class AddressRestrictions
{
    /// <summary>Specifies whether addresses that match restrictions configuration should or should not be restricted. Supported values: Allowed / NotAllowed.</summary>
    /// <seealso cref="RestrictionType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Hash of country-level restrictions that determine which addresses should or should not be restricted.</summary>
    [JsonProperty("restrictions")]
    public Dictionary<string, Restriction>? Restrictions { get; set; }
}
