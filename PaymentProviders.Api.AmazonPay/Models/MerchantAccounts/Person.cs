using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class Person
{
    /// <summary>Gets or sets the person full name.</summary>
    [JsonProperty("personFullName")]
    public string? PersonFullName { get; set; }

    /// <summary>Gets or sets the residential address.</summary>
    [JsonProperty("residentialAddress")]
    public AddressInfo? ResidentialAddress { get; set; }

    /// <summary>Gets or sets the date of birth.</summary>
    [JsonProperty("dateOfBirth")]
    public string? DateOfBirth { get; set; }
}
