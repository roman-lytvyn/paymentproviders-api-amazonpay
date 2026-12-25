using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class CreateCheckoutSessionRequest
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

    /// <summary>Login with Amazon client ID. Do not use the application ID.</summary>
    [JsonProperty("storeId")]
    public string? StoreId { get; set; }

    /// <summary>Specify shipping restrictions to prevent buyers from selecting unsupported addresses from their Amazon address book.</summary>
    [JsonProperty("deliverySpecifications")]
    public DeliverySpecifications? DeliverySpecifications { get; set; }

    /// <summary>Specify shipping address when CheckoutMode=ProcessOrder (Additional Payment Button, APB, mode).</summary>
    [JsonProperty("addressDetails")]
    public AddressDetails? AddressDetails { get; set; }

    /// <summary>Checkout Session Scopes</summary>
    /// <seealso cref="CheckoutSessionScope"/>
    [JsonProperty("scopes")]
    public List<string>? Scopes { get; set; }

    /// <summary>Metadata about how payment method on file charge permission will be used. Amazon Pay will use it to get additional information related to payment method on file.</summary>
    [JsonProperty("paymentMethodOnFileMetadata")]
    public PaymentMethodOnFileMetadata? PaymentMethodOnFileMetadata { get; set; }

    /// <summary>The buyer's saved payment method on file charge permission id with the merchant.</summary>
    [JsonProperty("chargePermissionId")]
    public string? ChargePermissionId { get; set; }
}
