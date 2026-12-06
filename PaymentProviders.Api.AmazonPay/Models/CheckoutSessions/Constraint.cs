using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class Constraint
{
    /// <summary>Code for any Checkout Session constraint(s).</summary>
    [JsonProperty("constraintId")]
    public string? ConstraintId { get; set; }

    /// <summary>Description of the Checkout Session constraint(s).</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }
}
