using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.AmazonPay.Transport;

namespace PaymentProviders.Api.AmazonPay.Models;

public class ContestDisputeRequest
{
    /// <summary>Evidences provided by the merchant to contest the dispute.</summary>
    [JsonProperty("merchantEvidences", ItemConverterType = typeof(FreeFormMapConverter))]
    public List<Dictionary<string, string>>? MerchantEvidences { get; set; }
}
