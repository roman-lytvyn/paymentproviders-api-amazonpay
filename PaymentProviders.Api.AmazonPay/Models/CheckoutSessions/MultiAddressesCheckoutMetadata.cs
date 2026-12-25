using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class MultiAddressesCheckoutMetadata
{
    /// <summary>Amazon Address ID from shippingAddressList in PayAndShipMultiAddress productType.</summary>
    [JsonProperty("addressId")]
    public string? AddressId { get; set; }

    /// <summary>Description of the Checkout Session constraint(s).</summary>
    [JsonProperty("price")]
    public Price? Price { get; set; }
}
