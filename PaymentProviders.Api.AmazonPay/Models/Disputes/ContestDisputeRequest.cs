using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class ContestDisputeRequest
{
    /// <summary>Evidences provided by the merchant to contest the dispute.</summary>
    [JsonProperty("merchantEvidences")]
    public List<Dictionary<string, dynamic>>? MerchantEvidences { get; set; }
}
