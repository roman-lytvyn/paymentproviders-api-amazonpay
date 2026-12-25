using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class DeliveryDetail
{
    /// <summary>The tracking number for the shipment provided by the shipping company.</summary>
    [JsonProperty("trackingNumber")]
    public string? TrackingNumber { get; set; }

    /// <summary>The shipping company code used for delivering goods to the customer.</summary>
    [JsonProperty("carrierCode")]
    public string? CarrierCode { get; set; }
}
