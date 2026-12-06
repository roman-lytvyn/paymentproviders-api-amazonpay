using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class CompleteCheckoutSessionRequest
{
    /// <summary>The total transaction amount that this CheckoutSession is associated with.</summary>
    [JsonProperty("chargeAmount")]
    public Price? ChargeAmount { get; set; }

    /// <summary>Total order amount, only use this parameter if you need to process additional payments after checkout.</summary>
    [JsonProperty("totalOrderAmount")]
    public Price? TotalOrderAmount { get; set; }
}
