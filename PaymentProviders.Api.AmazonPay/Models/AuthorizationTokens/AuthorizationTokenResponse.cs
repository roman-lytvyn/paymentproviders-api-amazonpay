using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class AuthorizationTokenResponse
{
    /// <summary>HS256 encoded JWT Token that will be used to make V2 API calls on behalf of the merchant.</summary>
    [JsonProperty("authorizationToken")]
    public string? AuthorizationToken { get; set; }
}
