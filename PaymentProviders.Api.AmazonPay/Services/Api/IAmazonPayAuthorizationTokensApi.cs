using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.AmazonPay.Models;
using Refit;

namespace PaymentProviders.Api.AmazonPay.Services.Api;

internal interface IAmazonPayAuthorizationTokensApi
{
    [Get("/v2/authorizationTokens/{mwsAuthToken}")]
    Task<ApiResponse<AuthorizationTokenResponse>> Get(string mwsAuthToken, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
