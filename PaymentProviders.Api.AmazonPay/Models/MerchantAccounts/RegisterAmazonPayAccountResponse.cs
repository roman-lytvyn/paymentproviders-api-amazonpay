using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class RegisterAmazonPayAccountResponse
{
    /// <summary>Gets or sets the unique reference id.</summary>
    [JsonProperty("uniqueReferenceId")]
    public string? UniqueReferenceId { get; set; }

    /// <summary>Gets or sets the merchant account id.</summary>
    [JsonProperty("merchantAccountId")]
    public string? MerchantAccountId { get; set; }
}
