using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class CreateRefundRequest
{
    /// <summary>Charge identifer.</summary>
    [JsonProperty("chargeId")]
    public string? ChargeId { get; set; }

    /// <summary>Amount to be refunded. Refund amount can be either 15% or 75 USD/GBP/EUR (whichever is less) above the captured amount.</summary>
    [JsonProperty("refundAmount")]
    public Price? RefundAmount { get; set; }

    /// <summary>Description shown on the buyer payment instrument statement.</summary>
    [JsonProperty("softDescriptor")]
    public string? SoftDescriptor { get; set; }
}
