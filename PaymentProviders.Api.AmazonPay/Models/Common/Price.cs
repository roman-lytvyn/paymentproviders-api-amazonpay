using Newtonsoft.Json;

namespace PaymentProviders.Api.AmazonPay.Models;

public class Price
{
    /// <summary>Transaction amount.</summary>
    [JsonProperty("amount")]
    public decimal? Amount { get; set; }

    /// <summary>Transaction currency code in ISO 4217 format. Example: USD.</summary>
    /// <seealso cref="Currency"/>
    [JsonProperty("currencyCode")]
    public string? CurrencyCode { get; set; }
}
