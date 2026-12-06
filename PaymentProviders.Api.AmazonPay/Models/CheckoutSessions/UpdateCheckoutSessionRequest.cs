using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class UpdateCheckoutSessionRequest
{
    /// <summary>URLs associated to the Checkout Session used for completing checkout</summary>
    [JsonProperty("webCheckoutDetails")]
    public WebCheckoutDetails? WebCheckoutDetails { get; set; }

    /// <summary>Payment details specified by the merchant, such as the amount and method for charging the buyer</summary>
    [JsonProperty("paymentDetails")]
    public PaymentDetails? PaymentDetails { get; set; }

    /// <summary>Merchant-provided order info.</summary>
    [JsonProperty("merchantMetadata")]
    public MerchantMetadata? MerchantMetadata { get; set; }

    /// <summary>Supplementary data.</summary>
    [JsonProperty("supplementaryData")]
    public string? SupplementaryData { get; set; }

    /// <summary>Merchant identifer of the Solution Provider (SP) - also known as ecommerce provider.</summary>
    [JsonProperty("platformId")]
    public string? PlatformId { get; set; }

    /// <summary>Payment service provider (PSP)-provided order information.</summary>
    [JsonProperty("providerMetadata")]
    public ProviderMetadata? ProviderMetadata { get; set; }

    /// <summary>Configure OneTime, Recurring or PaymentMethodOnFile payment chargePermissionType</summary>
    /// <seealso cref="ChargePermissionType"/>
    [JsonProperty("chargePermissionType")]
    public string? ChargePermissionType { get; set; }

    /// <summary>Metadata about how the recurring Charge Permission will be used. Amazon Pay only uses this information to calculate the Charge Permission expiration date and in buyer communication,</summary>
    [JsonProperty("recurringMetadata")]
    public RecurringMetadata? RecurringMetadata { get; set; }

    /// <summary>Metadata about the the addresses and the amounts selected by buyer on Merchant Review page in PayAndShipMultiAddress productType.</summary>
    [JsonProperty("multiAddressesCheckoutMetadata")]
    public List<MultiAddressesCheckoutMetadata>? MultiAddressesCheckoutMetadata { get; set; }
}
