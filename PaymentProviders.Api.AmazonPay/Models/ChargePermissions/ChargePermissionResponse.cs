using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class ChargePermissionResponse
{
    /// <summary>Charge Permission identifer.</summary>
    [JsonProperty("chargePermissionId")]
    public string? ChargePermissionId { get; set; }

    /// <summary>Limits that apply to this ChargePermission.</summary>
    [JsonProperty("limits")]
    public Limits? Limits { get; set; }

    /// <summary>The environment of the Amazon Pay API (live or sandbox).</summary>
    [JsonProperty("releaseEnvironment")]
    public string? ReleaseEnvironment { get; set; }

    /// <summary>Details about the buyer, such as their unique identifer, name, and email.</summary>
    [JsonProperty("buyer")]
    public Buyer? Buyer { get; set; }

    /// <summary>Shipping address selected by the buyer.</summary>
    [JsonProperty("shippingAddress")]
    public Address? ShippingAddress { get; set; }

    /// <summary>Billing address for buyer-selected payment instrument. Billing address is only available in EU or for PayOnly product type.</summary>
    [JsonProperty("billingAddress")]
    public Address? BillingAddress { get; set; }

    /// <summary>List of payment instruments selected by the buyer.</summary>
    [JsonProperty("paymentPreferences")]
    public List<PaymentPreferences>? PaymentPreferences { get; set; }

    /// <summary>Merchant-provided order info.</summary>
    [JsonProperty("merchantMetadata")]
    public MerchantMetadata? MerchantMetadata { get; set; }

    /// <summary>Merchant identifer of the Solution Provider (SP) - also known as ecommerce provider.</summary>
    [JsonProperty("platformId")]
    public string? PlatformId { get; set; }

    /// <summary>Universal Time Coordinated (UTC) date and time when the Charge Permission was created in ISO 8601 format.</summary>
    [JsonProperty("creationTimestamp")]
    public string? CreationTimestamp { get; set; }

    /// <summary>UTC date and time when the Charge Permission will expire in ISO 8601 format. The Charge Permission will expire 180 days after it's confirmed</summary>
    [JsonProperty("expirationTimestamp")]
    public string? ExpirationTimestamp { get; set; }

    /// <summary>State of the Charge Permission object.</summary>
    [JsonProperty("statusDetails")]
    public ChargePermissionStatusDetails? StatusDetails { get; set; }

    /// <summary>The currency that the buyer will be charged in ISO 4217 format.</summary>
    /// <seealso cref="Currency"/>
    [JsonProperty("presentmentCurrency")]
    public string? PresentmentCurrency { get; set; }

    /// <summary>The type of Charge Permission requested.</summary>
    /// <seealso cref="ChargePermissionType"/>
    [JsonProperty("chargePermissionType")]
    public string? ChargePermissionType { get; set; }

    /// <summary>Metadata about how the recurring Charge Permission will be used.</summary>
    [JsonProperty("recurringMetadata")]
    public RecurringMetadata? RecurringMetadata { get; set; }
}
