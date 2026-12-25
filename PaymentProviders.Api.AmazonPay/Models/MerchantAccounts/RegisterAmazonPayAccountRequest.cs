using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class RegisterAmazonPayAccountRequest
{
    /// <summary>Gets or sets the unique reference id.</summary>
    [JsonProperty("uniqueReferenceId")]
    public string? UniqueReferenceId { get; set; }

    /// <summary>Gets or sets the ledger currency.</summary>
    /// <seealso cref="LedgerCurrency"/>
    [JsonProperty("ledgerCurrency")]
    public string? LedgerCurrency { get; set; }

    /// <summary>Gets or sets the business details.</summary>
    [JsonProperty("businessInfo")]
    public BusinessInfo? BusinessInfo { get; set; }

    /// <summary>Gets or sets the primary contact person.</summary>
    [JsonProperty("primaryContactPerson")]
    public Person? PrimaryContactPerson { get; set; }
}
