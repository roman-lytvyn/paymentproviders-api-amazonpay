using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using Refit;

namespace PaymentProviders.Api.AmazonPay.Services.Api;

internal interface IAmazonPayBuyersApi
{
    [Get("/v2/buyers/{buyerToken}")]
    Task<ApiResponse<BuyerResponse>> Get(string buyerToken, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
