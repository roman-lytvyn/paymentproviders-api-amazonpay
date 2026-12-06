using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class CreateChargeRequest
{
    /// <summary>Charge Permission identifier.</summary>
    [JsonProperty("chargePermissionId")]
    public string? ChargePermissionId { get; set; }

    /// <summary>The total amount that has been captured using this Charge.</summary>
    [JsonProperty("chargeAmount")]
    public Price? ChargeAmount { get; set; }

    /// <summary>Boolean that indicates whether or not Charge should be captured immediately after a successful authorization.</summary>
    [JsonProperty("captureNow")]
    public bool? CaptureNow { get; set; }

    /// <summary>Description shown on the buyer payment instrument statement, if CaptureNow is set to true. Do not set this value if CaptureNow is set to false.</summary>
    [JsonProperty("softDescriptor")]
    public string? SoftDescriptor { get; set; }

    /// <summary>Platform ID for each Charge to set by Solution Providers</summary>
    [JsonProperty("platformId")]
    public string? PlatformId { get; set; }

    /// <summary>Boolean that indicates whether merchant can handle pending response.</summary>
    [JsonProperty("canHandlePendingAuthorization")]
    public bool? CanHandlePendingAuthorization { get; set; }

    /// <summary>Payment service provider (PSP)-provided order information.</summary>
    [JsonProperty("providerMetadata")]
    public ProviderMetadata? ProviderMetadata { get; set; }

    /// <summary>Merchant-provided order info.</summary>
    [JsonProperty("merchantMetadata")]
    public MerchantMetadata? MerchantMetadata { get; set; }

    /// <summary>Represents who initiated the payment.</summary>
    /// <seealso cref="ChargeInitiator"/>
    [JsonProperty("chargeInitiator")]
    public string? ChargeInitiator { get; set; }

    /// <summary>Channel of transaction.</summary>
    /// <seealso cref="Channel"/>
    [JsonProperty("channel")]
    public string? Channel { get; set; }

    /// <summary>URLs associated to the Checkout Session used for completing checkout</summary>
    [JsonProperty("webCheckoutDetails")]
    public WebCheckoutDetails? WebCheckoutDetails { get; set; }
}
