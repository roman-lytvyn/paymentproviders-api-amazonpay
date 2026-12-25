using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class FinalizeCheckoutSessionRequest
{
    /// <summary>Gets or sets the payment intent.</summary>
    /// <seealso cref="PaymentIntent"/>
    [JsonProperty("paymentIntent")]
    public string? PaymentIntent { get; set; }

    /// <summary>Gets or sets can handle pending authorization.</summary>
    [JsonProperty("canHandlePendingAuthorization")]
    public bool? CanHandlePendingAuthorization { get; set; }

    /// <summary>Gets or sets supplementary data.</summary>
    [JsonProperty("supplementaryData")]
    public string? SupplementaryData { get; set; }

    /// <summary>Gets or sets shipping address.</summary>
    [JsonProperty("shippingAddress")]
    public Address? ShippingAddress { get; set; }

    /// <summary>Gets or sets billing address.</summary>
    [JsonProperty("billingAddress")]
    public Address? BillingAddress { get; set; }

    /// <summary>Gets or sets charge amount.</summary>
    [JsonProperty("chargeAmount")]
    public Price? ChargeAmount { get; set; }

    /// <summary>Gets or sets total order amount.</summary>
    [JsonProperty("totalOrderAmount")]
    public Price? TotalOrderAmount { get; set; }
}
