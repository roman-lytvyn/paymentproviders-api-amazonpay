using System.Collections.Generic;
using PaymentProviders.Api.AmazonPay.Transport;

namespace PaymentProviders.Api.AmazonPay.Models;

/// <summary>Optional query parameters of <c>AuthorizationTokens.GetAsync</c>.</summary>
public class AuthorizationTokensGetOptions
{
    /// <summary>The merchant the token belongs to.</summary>
    public string? MerchantId { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        AmazonPayQuery.From(null)
            .Add("merchantId", MerchantId)
            .Values;
}
