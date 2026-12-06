using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class DeliverySpecifications
{
    /// <summary>Special restrictions, for example to prohibit buyers from selecting PO boxes.</summary>
    /// <seealso cref="SpecialRestriction"/>
    [JsonProperty("specialRestrictions")]
    public List<string>? SpecialRestrictions { get; set; }

    /// <summary>Country-based address restrictions.</summary>
    [JsonProperty("addressRestrictions")]
    public AddressRestrictions? AddressRestrictions { get; set; }
}
