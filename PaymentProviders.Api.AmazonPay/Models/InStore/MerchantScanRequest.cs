using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class MerchantScanRequest
{
    /// <summary>Buyer scan data that is scanned by a store associate.</summary>
    [JsonProperty("scanData")]
    public string? ScanData { get; set; }

    /// <summary>The identifier for this API request, which you define and which must be unique for every single API request.</summary>
    [JsonProperty("scanReferenceId")]
    public string? ScanReferenceId { get; set; }

    /// <summary>Merchant settlement currency.</summary>
    /// <seealso cref="Currency"/>
    [JsonProperty("ledgerCurrency")]
    public string? LedgerCurrency { get; set; }

    /// <summary>Merchant country of establishment.</summary>
    [JsonProperty("merchantCOE")]
    public string? MerchantCOE { get; set; }

    /// <summary>Information on the store location.</summary>
    [JsonProperty("storeLocation")]
    public StoreLocation? StoreLocation { get; set; }

    /// <summary>This is a composite object. It includes merchant note, custom information, and communication context, as described below.</summary>
    [JsonProperty("metadata")]
    public Metadata? Metadata { get; set; }
}
